using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace COMP2139_ICE.Migrations
{
    /// <inheritdoc />
    public partial class comments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DatePosted",
                table: "ProjectComments",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "ProjectCommentId",
                table: "ProjectComments",
                newName: "CommentId");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "ProjectComments",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "ProjectComments",
                newName: "DatePosted");

            migrationBuilder.RenameColumn(
                name: "CommentId",
                table: "ProjectComments",
                newName: "ProjectCommentId");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "ProjectComments",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
