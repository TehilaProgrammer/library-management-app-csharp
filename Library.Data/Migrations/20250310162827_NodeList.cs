using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class NodeList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Node_NodeId",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Node_Node_DownId",
                table: "Node");

            migrationBuilder.DropForeignKey(
                name: "FK_Node_Node_LeftId",
                table: "Node");

            migrationBuilder.DropForeignKey(
                name: "FK_Node_Node_RightId",
                table: "Node");

            migrationBuilder.DropForeignKey(
                name: "FK_Node_Node_UpId",
                table: "Node");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Node",
                table: "Node");

            migrationBuilder.RenameTable(
                name: "Node",
                newName: "Nodes");

            migrationBuilder.RenameIndex(
                name: "IX_Node_UpId",
                table: "Nodes",
                newName: "IX_Nodes_UpId");

            migrationBuilder.RenameIndex(
                name: "IX_Node_RightId",
                table: "Nodes",
                newName: "IX_Nodes_RightId");

            migrationBuilder.RenameIndex(
                name: "IX_Node_LeftId",
                table: "Nodes",
                newName: "IX_Nodes_LeftId");

            migrationBuilder.RenameIndex(
                name: "IX_Node_DownId",
                table: "Nodes",
                newName: "IX_Nodes_DownId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Nodes",
                table: "Nodes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Nodes_NodeId",
                table: "Books",
                column: "NodeId",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Nodes_Nodes_DownId",
                table: "Nodes",
                column: "DownId",
                principalTable: "Nodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Nodes_Nodes_LeftId",
                table: "Nodes",
                column: "LeftId",
                principalTable: "Nodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Nodes_Nodes_RightId",
                table: "Nodes",
                column: "RightId",
                principalTable: "Nodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Nodes_Nodes_UpId",
                table: "Nodes",
                column: "UpId",
                principalTable: "Nodes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Nodes_NodeId",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Nodes_Nodes_DownId",
                table: "Nodes");

            migrationBuilder.DropForeignKey(
                name: "FK_Nodes_Nodes_LeftId",
                table: "Nodes");

            migrationBuilder.DropForeignKey(
                name: "FK_Nodes_Nodes_RightId",
                table: "Nodes");

            migrationBuilder.DropForeignKey(
                name: "FK_Nodes_Nodes_UpId",
                table: "Nodes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Nodes",
                table: "Nodes");

            migrationBuilder.RenameTable(
                name: "Nodes",
                newName: "Node");

            migrationBuilder.RenameIndex(
                name: "IX_Nodes_UpId",
                table: "Node",
                newName: "IX_Node_UpId");

            migrationBuilder.RenameIndex(
                name: "IX_Nodes_RightId",
                table: "Node",
                newName: "IX_Node_RightId");

            migrationBuilder.RenameIndex(
                name: "IX_Nodes_LeftId",
                table: "Node",
                newName: "IX_Node_LeftId");

            migrationBuilder.RenameIndex(
                name: "IX_Nodes_DownId",
                table: "Node",
                newName: "IX_Node_DownId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Node",
                table: "Node",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Node_NodeId",
                table: "Books",
                column: "NodeId",
                principalTable: "Node",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Node_Node_DownId",
                table: "Node",
                column: "DownId",
                principalTable: "Node",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Node_Node_LeftId",
                table: "Node",
                column: "LeftId",
                principalTable: "Node",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Node_Node_RightId",
                table: "Node",
                column: "RightId",
                principalTable: "Node",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Node_Node_UpId",
                table: "Node",
                column: "UpId",
                principalTable: "Node",
                principalColumn: "Id");
        }
    }
}
