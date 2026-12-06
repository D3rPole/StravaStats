using Microsoft.Data.Sqlite;
using StravaStats.Model;
using System.Diagnostics;
using System.Text.Json;
using Activity = StravaStats.Model.Activity;

namespace StravaStats.Services
{
    public class ActivityService
    {
        private readonly ILogger<ActivityService> logger;

        public ActivityService(ILogger<ActivityService> logger, IConfiguration configuration)
        {
            this.logger = logger;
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
                    await activity.MatchRoads(activitiesPath);
                    loaded++;
                    logger.LogInformation($"Created cached Activity for {accountName}: {activity.ActivityHeader.Id} ({loaded} / {stravaFilesToCreate.Count})");
                    activitiesToSave.Add(activity);
                });
                tasks.Add(task);
            }
            Task.WaitAll(tasks);
            await SaveActivities(accountName, activitiesToSave);
            return activitiesToSave.Concat(cachedActivities).ToList();
        }

        private async Task<List<Activity>> LoadActivities(string account)
        {
            try
            {
                return [];
            }
            catch (Exception ex)
            {
                logger.LogError("Couldn't load activities from database\n{0}", ex.ToString());
                return [];
            }
        }

        private async Task SaveActivities(string account, List<Activity> activities)
        {
            SqliteTransaction? tx = null;
            try
            {
                
            }
            catch (Exception ex)
            {
                if (tx is not null)
                    tx.Rollback();
                logger.LogError("Failed to save activities to database\n{0}", ex.ToString());
            }
            finally
            {
                if (tx is not null)
                    await tx.DisposeAsync();
            }
        }
    }
}
