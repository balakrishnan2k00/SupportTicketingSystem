using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportTicketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cst_user",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cst_user", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cst_ticket",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cst_ticket", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cst_ticket_cst_user_AssignedToUserId",
                        column: x => x.AssignedToUserId,
                        principalTable: "cst_user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cst_ticket_cst_user_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "cst_user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cst_ticketcomment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommentText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cst_ticketcomment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cst_ticketcomment_cst_ticket_TicketId",
                        column: x => x.TicketId,
                        principalTable: "cst_ticket",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cst_ticketcomment_cst_user_UserId",
                        column: x => x.UserId,
                        principalTable: "cst_user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cst_ticket_AssignedToUserId",
                table: "cst_ticket",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_cst_ticket_CreatedByUserId",
                table: "cst_ticket",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_cst_ticketcomment_TicketId",
                table: "cst_ticketcomment",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_cst_ticketcomment_UserId",
                table: "cst_ticketcomment",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cst_ticketcomment");

            migrationBuilder.DropTable(
                name: "cst_ticket");

            migrationBuilder.DropTable(
                name: "cst_user");
        }
    }
}
