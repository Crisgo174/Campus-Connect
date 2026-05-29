using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityRepliesFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommunityReply_CommunityPosts_CommunityPostId",
                table: "CommunityReply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommunityReply",
                table: "CommunityReply");

            migrationBuilder.RenameTable(
                name: "CommunityReply",
                newName: "CommunityReplies");

            migrationBuilder.RenameIndex(
                name: "IX_CommunityReply_CommunityPostId",
                table: "CommunityReplies",
                newName: "IX_CommunityReplies_CommunityPostId");

            migrationBuilder.AlterColumn<int>(
                name: "CommunityPostId",
                table: "CommunityReplies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "PostId",
                table: "CommunityReplies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommunityReplies",
                table: "CommunityReplies",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityReplies_PostId",
                table: "CommunityReplies",
                column: "PostId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityReplies_CommunityPosts_CommunityPostId",
                table: "CommunityReplies",
                column: "CommunityPostId",
                principalTable: "CommunityPosts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityReplies_CommunityPosts_PostId",
                table: "CommunityReplies",
                column: "PostId",
                principalTable: "CommunityPosts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommunityReplies_CommunityPosts_CommunityPostId",
                table: "CommunityReplies");

            migrationBuilder.DropForeignKey(
                name: "FK_CommunityReplies_CommunityPosts_PostId",
                table: "CommunityReplies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CommunityReplies",
                table: "CommunityReplies");

            migrationBuilder.DropIndex(
                name: "IX_CommunityReplies_PostId",
                table: "CommunityReplies");

            migrationBuilder.DropColumn(
                name: "PostId",
                table: "CommunityReplies");

            migrationBuilder.RenameTable(
                name: "CommunityReplies",
                newName: "CommunityReply");

            migrationBuilder.RenameIndex(
                name: "IX_CommunityReplies_CommunityPostId",
                table: "CommunityReply",
                newName: "IX_CommunityReply_CommunityPostId");

            migrationBuilder.AlterColumn<int>(
                name: "CommunityPostId",
                table: "CommunityReply",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CommunityReply",
                table: "CommunityReply",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityReply_CommunityPosts_CommunityPostId",
                table: "CommunityReply",
                column: "CommunityPostId",
                principalTable: "CommunityPosts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
