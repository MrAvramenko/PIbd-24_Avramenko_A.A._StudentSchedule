using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StudentSchedule.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "classrooms",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    capacity = table.Column<int>(type: "integer", nullable: false),
                    room_type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classrooms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "curriculum_entries",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    course = table.Column<int>(type: "integer", nullable: false),
                    discipline_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    lecture_count = table.Column<int>(type: "integer", nullable: false),
                    laboratory_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_curriculum_entries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "student_groups",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    size = table.Column<int>(type: "integer", nullable: false),
                    course = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "teachers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teachers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "scheduled_lessons",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    student_group_id = table.Column<int>(type: "integer", nullable: false),
                    classroom_id = table.Column<int>(type: "integer", nullable: false),
                    teacher_id = table.Column<int>(type: "integer", nullable: false),
                    curriculum_entry_id = table.Column<int>(type: "integer", nullable: false),
                    lesson_date = table.Column<DateTime>(type: "date", nullable: false),
                    pair_number = table.Column<int>(type: "integer", nullable: false),
                    lesson_type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_scheduled_lessons", x => x.id);
                    table.ForeignKey(
                        name: "FK_scheduled_lessons_classrooms_classroom_id",
                        column: x => x.classroom_id,
                        principalTable: "classrooms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_scheduled_lessons_curriculum_entries_curriculum_entry_id",
                        column: x => x.curriculum_entry_id,
                        principalTable: "curriculum_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_scheduled_lessons_student_groups_student_group_id",
                        column: x => x.student_group_id,
                        principalTable: "student_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_scheduled_lessons_teachers_teacher_id",
                        column: x => x.teacher_id,
                        principalTable: "teachers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teaching_assignments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    teacher_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_teaching_assignments_teachers_teacher_id",
                        column: x => x.teacher_id,
                        principalTable: "teachers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teaching_assignment_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    teaching_assignment_id = table.Column<int>(type: "integer", nullable: false),
                    curriculum_entry_id = table.Column<int>(type: "integer", nullable: false),
                    allowed_kinds = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_assignment_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_teaching_assignment_items_curriculum_entries_curriculum_ent~",
                        column: x => x.curriculum_entry_id,
                        principalTable: "curriculum_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teaching_assignment_items_teaching_assignments_teaching_ass~",
                        column: x => x.teaching_assignment_id,
                        principalTable: "teaching_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_classrooms_number",
                table: "classrooms",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_scheduled_lessons_classroom_id",
                table: "scheduled_lessons",
                column: "classroom_id");

            migrationBuilder.CreateIndex(
                name: "IX_scheduled_lessons_curriculum_entry_id",
                table: "scheduled_lessons",
                column: "curriculum_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_scheduled_lessons_student_group_id",
                table: "scheduled_lessons",
                column: "student_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_scheduled_lessons_teacher_id",
                table: "scheduled_lessons",
                column: "teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_assignment_items_curriculum_entry_id",
                table: "teaching_assignment_items",
                column: "curriculum_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_assignment_items_teaching_assignment_id_curriculum~",
                table: "teaching_assignment_items",
                columns: new[] { "teaching_assignment_id", "curriculum_entry_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teaching_assignments_teacher_id",
                table: "teaching_assignments",
                column: "teacher_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "scheduled_lessons");

            migrationBuilder.DropTable(
                name: "teaching_assignment_items");

            migrationBuilder.DropTable(
                name: "classrooms");

            migrationBuilder.DropTable(
                name: "student_groups");

            migrationBuilder.DropTable(
                name: "curriculum_entries");

            migrationBuilder.DropTable(
                name: "teaching_assignments");

            migrationBuilder.DropTable(
                name: "teachers");
        }
    }
}
