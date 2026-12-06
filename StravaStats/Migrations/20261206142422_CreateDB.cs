using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StravaStats.Migrations;

/// <inheritdoc />
public partial class _20261206142422_CreateDB : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ActivityHeader",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Distance = table.Column<double>(type: "REAL", nullable: true),
                MovingTime = table.Column<double>(type: "REAL", nullable: true),
                ElapsedTime = table.Column<double>(type: "REAL", nullable: true),
                Type = table.Column<string>(type: "TEXT", nullable: false),
                SportType = table.Column<string>(type: "TEXT", nullable: false),
                WorkoutType = table.Column<int>(type: "INTEGER", nullable: true),
                StartDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                StartLocalDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                TimeZone = table.Column<string>(type: "TEXT", nullable: false),
                LocationCity = table.Column<string>(type: "TEXT", nullable: false),
                LocationCountry = table.Column<string>(type: "TEXT", nullable: false),
                AverageSpeed = table.Column<double>(type: "REAL", nullable: true),
                MaxSpeed = table.Column<double>(type: "REAL", nullable: true),
                AverageWatt = table.Column<double>(type: "REAL", nullable: true),
                Kilojoules = table.Column<double>(type: "REAL", nullable: true),
                AverageHeartRate = table.Column<double>(type: "REAL", nullable: true),
                MaxHeartRate = table.Column<double>(type: "REAL", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActivityHeader", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MetricSummary",
            columns: table => new
            {
                MetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                MaxPosition = table.Column<string>(type: "TEXT", nullable: false),
                MinPosition = table.Column<string>(type: "TEXT", nullable: false),
                Total = table.Column<double>(type: "REAL", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MetricSummary", x => x.MetricSummaryId);
            });

        migrationBuilder.CreateTable(
            name: "Metrics",
            columns: table => new
            {
                MetricsId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                HeartRateMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                SpeedMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                GradeMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                WattageMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                AccelerationMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Metrics", x => x.MetricsId);
                table.ForeignKey(
                    name: "FK_Metrics_MetricSummary_AccelerationMetricSummaryId",
                    column: x => x.AccelerationMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metrics_MetricSummary_GradeMetricSummaryId",
                    column: x => x.GradeMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metrics_MetricSummary_HeartRateMetricSummaryId",
                    column: x => x.HeartRateMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metrics_MetricSummary_SpeedMetricSummaryId",
                    column: x => x.SpeedMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metrics_MetricSummary_WattageMetricSummaryId",
                    column: x => x.WattageMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Graph",
            columns: table => new
            {
                GraphId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AllMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                UphillMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                DownhillMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                DistanceMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                ActiveTimeMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                TotalTimeMetricSummaryId = table.Column<long>(type: "INTEGER", nullable: false),
                CitiesPassed = table.Column<string>(type: "TEXT", nullable: false),
                RegionsPassed = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Graph", x => x.GraphId);
                table.ForeignKey(
                    name: "FK_Graph_MetricSummary_ActiveTimeMetricSummaryId",
                    column: x => x.ActiveTimeMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Graph_MetricSummary_DistanceMetricSummaryId",
                    column: x => x.DistanceMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Graph_MetricSummary_TotalTimeMetricSummaryId",
                    column: x => x.TotalTimeMetricSummaryId,
                    principalTable: "MetricSummary",
                    principalColumn: "MetricSummaryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Graph_Metrics_AllMetricsMetricsId",
                    column: x => x.AllMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Graph_Metrics_DownhillMetricsMetricsId",
                    column: x => x.DownhillMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Graph_Metrics_UphillMetricsMetricsId",
                    column: x => x.UphillMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Activities",
            columns: table => new
            {
                ActivityId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ActivityHeaderId = table.Column<long>(type: "INTEGER", nullable: false),
                GraphId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Activities", x => x.ActivityId);
                table.ForeignKey(
                    name: "FK_Activities_ActivityHeader_ActivityHeaderId",
                    column: x => x.ActivityHeaderId,
                    principalTable: "ActivityHeader",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Activities_Graph_GraphId",
                    column: x => x.GraphId,
                    principalTable: "Graph",
                    principalColumn: "GraphId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Edge",
            columns: table => new
            {
                EdgeKey = table.Column<string>(type: "TEXT", nullable: false),
                ActivityIds = table.Column<string>(type: "TEXT", nullable: false),
                AllMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                UphillMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                DownhillMetricsMetricsId = table.Column<long>(type: "INTEGER", nullable: false),
                GraphId = table.Column<long>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Edge", x => x.EdgeKey);
                table.ForeignKey(
                    name: "FK_Edge_Graph_GraphId",
                    column: x => x.GraphId,
                    principalTable: "Graph",
                    principalColumn: "GraphId");
                table.ForeignKey(
                    name: "FK_Edge_Metrics_AllMetricsMetricsId",
                    column: x => x.AllMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Edge_Metrics_DownhillMetricsMetricsId",
                    column: x => x.DownhillMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Edge_Metrics_UphillMetricsMetricsId",
                    column: x => x.UphillMetricsMetricsId,
                    principalTable: "Metrics",
                    principalColumn: "MetricsId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TrackingPoint",
            columns: table => new
            {
                TrackingPointId = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Time = table.Column<int>(type: "INTEGER", nullable: false),
                HeartRate = table.Column<double>(type: "REAL", nullable: true),
                VelocitySmooth = table.Column<double>(type: "REAL", nullable: false),
                Grade = table.Column<double>(type: "REAL", nullable: true),
                Watt = table.Column<double>(type: "REAL", nullable: true),
                Acceleration = table.Column<double>(type: "REAL", nullable: true),
                Moving = table.Column<bool>(type: "INTEGER", nullable: true),
                Altitude = table.Column<double>(type: "REAL", nullable: true),
                Latitude = table.Column<double>(type: "REAL", nullable: false),
                Longitude = table.Column<double>(type: "REAL", nullable: false),
                Distance = table.Column<double>(type: "REAL", nullable: false),
                ActivityId = table.Column<long>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TrackingPoint", x => x.TrackingPointId);
                table.ForeignKey(
                    name: "FK_TrackingPoint_Activities_ActivityId",
                    column: x => x.ActivityId,
                    principalTable: "Activities",
                    principalColumn: "ActivityId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Activities_ActivityHeaderId",
            table: "Activities",
            column: "ActivityHeaderId");

        migrationBuilder.CreateIndex(
            name: "IX_Activities_GraphId",
            table: "Activities",
            column: "GraphId");

        migrationBuilder.CreateIndex(
            name: "IX_Edge_AllMetricsMetricsId",
            table: "Edge",
            column: "AllMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Edge_DownhillMetricsMetricsId",
            table: "Edge",
            column: "DownhillMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Edge_GraphId",
            table: "Edge",
            column: "GraphId");

        migrationBuilder.CreateIndex(
            name: "IX_Edge_UphillMetricsMetricsId",
            table: "Edge",
            column: "UphillMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_ActiveTimeMetricSummaryId",
            table: "Graph",
            column: "ActiveTimeMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_AllMetricsMetricsId",
            table: "Graph",
            column: "AllMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_DistanceMetricSummaryId",
            table: "Graph",
            column: "DistanceMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_DownhillMetricsMetricsId",
            table: "Graph",
            column: "DownhillMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_TotalTimeMetricSummaryId",
            table: "Graph",
            column: "TotalTimeMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Graph_UphillMetricsMetricsId",
            table: "Graph",
            column: "UphillMetricsMetricsId");

        migrationBuilder.CreateIndex(
            name: "IX_Metrics_AccelerationMetricSummaryId",
            table: "Metrics",
            column: "AccelerationMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Metrics_GradeMetricSummaryId",
            table: "Metrics",
            column: "GradeMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Metrics_HeartRateMetricSummaryId",
            table: "Metrics",
            column: "HeartRateMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Metrics_SpeedMetricSummaryId",
            table: "Metrics",
            column: "SpeedMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_Metrics_WattageMetricSummaryId",
            table: "Metrics",
            column: "WattageMetricSummaryId");

        migrationBuilder.CreateIndex(
            name: "IX_TrackingPoint_ActivityId",
            table: "TrackingPoint",
            column: "ActivityId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Edge");

        migrationBuilder.DropTable(
            name: "TrackingPoint");

        migrationBuilder.DropTable(
            name: "Activities");

        migrationBuilder.DropTable(
            name: "ActivityHeader");

        migrationBuilder.DropTable(
            name: "Graph");

        migrationBuilder.DropTable(
            name: "Metrics");

        migrationBuilder.DropTable(
            name: "MetricSummary");
    }
}
