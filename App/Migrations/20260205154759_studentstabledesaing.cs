using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class studentstabledesaing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Scholarship",
                table: "Students",
                type: "DECIMAL(6,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Students",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AttendanceForm",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDT",
                table: "Students",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_BirthDate",
                table: "Students",
                sql: "[BirthDate] < GETDATE()");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Email",
                table: "Students",
                sql: "[Email] LIKE '%@%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StudentAttendanceForm",
                table: "Students",
                sql: "[AttendanceForm] IN ('Offline', 'Online', 'Hybrid')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_Email",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BirthDate",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Email",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_StudentAttendanceForm",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AttendanceForm",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "RegistrationDT",
                table: "Students");

            migrationBuilder.AlterColumn<decimal>(
                name: "Scholarship",
                table: "Students",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(6,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
