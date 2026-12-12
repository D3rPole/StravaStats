using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StravaStats.Model;
using System.Diagnostics;
using System.Text.Json;
using Activity = StravaStats.Model.Activity;

namespace StravaStats.Services
{
    public class ActivityService
    {
        private readonly ILogger<ActivityService> logger;
        private readonly IConfiguration configuration;
        private readonly IDbContextFactory<DatabaseContext> factory;

        public ActivityService(ILogger<ActivityService> logger, IConfiguration configuration, IDbContextFactory<DatabaseContext> factory)
        {
            this.logger = logger;
            this.configuration = configuration;
            this.factory = factory;
        }

        public async Task<List<Activity>> GetActivities(string activitiesPath, string accountName)
        {
            string stravaActivitiesPath = Path.Combine(activitiesPath, AppData.ActivitiesStravaFileLocation);
            string activityCache = Path.Combine(activitiesPath, AppData.ActivitiesCacheLocation);

            if (!Directory.Exists(activitiesPath))
                Directory.CreateDirectory(activitiesPath);

            if (!Directory.Exists(activityCache))
                Directory.CreateDirectory(activityCache);

            if (!Directory.Exists(stravaActivitiesPath))
                Directory.CreateDirectory(stravaActivitiesPath);

            var cachedActivities = await LoadActivities(accountName);
            logger.LogInformation($"Loaded {cachedActivities.Count} Activities for {accountName} from DB");

            List<Task> tasks = [];
            List<Activity> activities = [];
            List<Activity> activitiesToSave = [];
            List<string> stravaFiles = Directory.EnumerateFiles(stravaActivitiesPath).ToList();
            List<string> stravaFilesToCreate = [];
            foreach (string stravaFile in stravaFiles)
            {
                if (!long.TryParse(Path.GetFileNameWithoutExtension(stravaFile), out long activityId))
                    continue;
                if (cachedActivities.Any(a => a.ActivityId == activityId))
                    continue;
                stravaFilesToCreate.Add(stravaFile);
            }
            logger.LogInformation($"Found {stravaFiles.Count} Activities for {accountName}. {stravaFilesToCreate.Count} Need to be Parsed.");
            int loaded = 0;
            foreach (string stravaFile in stravaFilesToCreate)
            {
                if (!long.TryParse(Path.GetFileNameWithoutExtension(stravaFile), out long activityId))
                    continue;
                if (cachedActivities.Any(a => a.ActivityId == activityId))
                    continue;
                var task = Task.Run(async () =>
                {
                    using var stravaFileStream = File.OpenRead(stravaFile);
                    var rawActivity = JsonSerializer.Deserialize<RawActivity>(stravaFileStream);
                    if (rawActivity is null)
                    {
                        logger.LogError($"Couldn't load Activity: {stravaFile}");
                        return;
                    }
                    if (rawActivity.Distance is null)
                    {
                        logger.LogError($"Activity {stravaFile} has no distance. Data is corrupted or gps data is missing.");
                        return;
                    }
                    var activity = new Activity(rawActivity);
                    activity.Account = accountName;
                    await activity.MatchRoads(activitiesPath);
                    loaded++;
                    logger.LogInformation($"Created cached Activity for {accountName}: {activity.ActivityHeader.Id} ({loaded} / {stravaFilesToCreate.Count})");
                    activitiesToSave.Add(activity);
                });
                tasks.Add(task);
            }
            Task.WaitAll(tasks);
            return activitiesToSave.Concat(cachedActivities).ToList();
        }

        private async Task SaveActivity(Activity activity, SqliteTransaction? tx = null)
        {
            using var databaseContext = await factory.CreateDbContextAsync();
            DatabaseContext context = databaseContext;
            if (context.Activities.Any(a => a.ActivityId == activity.ActivityId && a.Account == activity.Account))
            {
                context.Activities.Update(activity);
            }
            else
            {
                context.Activities.Add(activity);
            }
            await context.SaveChangesAsync();
        }

        private async Task<List<Activity>> LoadActivities(string account)
        {
            try
            {
                using var databaseContext = await factory.CreateDbContextAsync();
                databaseContext.Activities.Load();
                return databaseContext.Activities.Include(a => a.ActivityHeader).Include(a => a.Graph).Where(a => a.Account == account).ToList();
            }
            catch (Exception ex)
            {
                logger.LogError("Couldn't load activities from database\n{0}", ex.ToString());
                return [];
            }
        }

        public async Task SaveActivities(List<Activity> activities)
        {
            using var db = await factory.CreateDbContextAsync();

            foreach (var activity in activities)
            {
                try
                {
                    if (activity.Graph is null)
                    {
                        logger.LogWarning("Skipping activity {Id}: no graph (Valhalla failed?)", activity.ActivityId);
                        continue;
                    }

                    bool exists = await db.Activities.AnyAsync(a => a.ActivityId == activity.ActivityId && a.Account == activity.Account);
                    if (exists)
                        continue;// db.Activities.Update(activity);
                    else
                        db.Activities.Add(activity);

                    await db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to save activity {Id}", activity.ActivityId);
                }
                finally
                {
                    db.ChangeTracker.Clear();
                }
            }
        }
    }
}
