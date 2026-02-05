using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class obnova2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjects_Subject_SubjectsId",
                table: "TeacherSubjects");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjects_Teacher_TeachersId",
                table: "TeacherSubjects");

            migrationBuilder.RenameColumn(
                name: "TeachersId",
                table: "TeacherSubjects",
                newName: "Teacher");

            migrationBuilder.RenameColumn(
                name: "SubjectsId",
                table: "TeacherSubjects",
                newName: "Subject");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherSubjects_TeachersId",
                table: "TeacherSubjects",
                newName: "IX_TeacherSubjects_Teacher");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Teacher",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 25000m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Teacher",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Teacher",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Subject",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Subject",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "StudentPassports",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Groups",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    Department = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Department_Subject_Department",
                        column: x => x.Department,
                        principalTable: "Subject",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Department_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Teacher_Email",
                table: "Teacher",
                column: "Email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_NotEmptyName2",
                table: "Teacher",
                sql: "[FirstName] <> ''");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Salary",
                table: "Teacher",
                sql: "[Salary] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_NotEmptyName1",
                table: "Subject",
                sql: "[Name] <> ''");

            migrationBuilder.AddCheckConstraint(
                name: "CK_NotEmptyName",
                table: "Groups",
                sql: "[Name] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Department_Department",
                table: "Department",
                column: "Department");

            migrationBuilder.CreateIndex(
                name: "IX_Department_SubjectId",
                table: "Department",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjects_Subject_Teacher",
                table: "TeacherSubjects",
                column: "Teacher",
                principalTable: "Subject",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjects_Teacher_Subject",
                table: "TeacherSubjects",
                column: "Subject",
                principalTable: "Teacher",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjects_Subject_Teacher",
                table: "TeacherSubjects");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjects_Teacher_Subject",
                table: "TeacherSubjects");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropIndex(
                name: "IX_Teacher_Email",
                table: "Teacher");

            migrationBuilder.DropCheckConstraint(
                name: "CK_NotEmptyName2",
                table: "Teacher");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Salary",
                table: "Teacher");

            migrationBuilder.DropCheckConstraint(
                name: "CK_NotEmptyName1",
                table: "Subject");

            migrationBuilder.DropCheckConstraint(
                name: "CK_NotEmptyName",
                table: "Groups");

            migrationBuilder.RenameColumn(
                name: "Teacher",
                table: "TeacherSubjects",
                newName: "TeachersId");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "TeacherSubjects",
                newName: "SubjectsId");

            migrationBuilder.RenameIndex(
                name: "IX_TeacherSubjects_Teacher",
                table: "TeacherSubjects",
                newName: "IX_TeacherSubjects_TeachersId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Teacher",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 25000m);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Teacher",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Teacher",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Subject",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Subject",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "StudentPassports",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(9)",
                oldMaxLength: 9);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Groups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjects_Subject_SubjectsId",
                table: "TeacherSubjects",
                column: "SubjectsId",
                principalTable: "Subject",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjects_Teacher_TeachersId",
                table: "TeacherSubjects",
                column: "TeachersId",
                principalTable: "Teacher",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
