using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StravaStats.Migrations;

/// <inheritdoc />
public partial class _20261210201442_UpdateDB_1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Activities_ActivityHeader_ActivityHeaderId",
            table: "Activities");

        migrationBuilder.DropForeignKey(
            name: "FK_Activities_Graph_GraphId",
            table: "Activities");

        migrationBuilder.AlterColumn<long>(
            name: "GraphId",
            table: "Activities",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "INTEGER");

        migrationBuilder.AlterColumn<long>(
            name: "ActivityHeaderId",
            table: "Activities",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "INTEGER");

        migrationBuilder.AddForeignKey(
            name: "FK_Activities_ActivityHeader_ActivityHeaderId",
            table: "Activities",
            column: "ActivityHeaderId",
            principalTable: "ActivityHeader",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Activities_Graph_GraphId",
            table: "Activities",
            column: "GraphId",
            principalTable: "Graph",
            principalColumn: "GraphId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Activities_ActivityHeader_ActivityHeaderId",
            table: "Activities");

        migrationBuilder.DropForeignKey(
            name: "FK_Activities_Graph_GraphId",
            table: "Activities");

        migrationBuilder.AlterColumn<long>(
            name: "GraphId",
            table: "Activities",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AlterColumn<long>(
            name: "ActivityHeaderId",
            table: "Activities",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Activities_ActivityHeader_ActivityHeaderId",
            table: "Activities",
            column: "ActivityHeaderId",
            principalTable: "ActivityHeader",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Activities_Graph_GraphId",
            table: "Activities",
            column: "GraphId",
            principalTable: "Graph",
            principalColumn: "GraphId",
            onDelete: ReferentialAction.Cascade);
    }
}
