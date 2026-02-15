using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SupportTicketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "cst_user",
                columns: new[] { "Id", "CreatedAt", "Email", "PasswordHash", "Role", "UserName" },
                values: new object[,]
                {
                    { new Guid("29925bfe-256f-4152-801e-4e5157f76247"), new DateTime(2026, 2, 15, 10, 46, 17, 211, DateTimeKind.Utc).AddTicks(1383), "john@example.com", "hashedpassword", "Customer", "johndoe" },
                    { new Guid("afebbb4b-7f34-49e6-8e67-ce84cf8ad50a"), new DateTime(2026, 2, 15, 10, 46, 17, 211, DateTimeKind.Utc).AddTicks(1389), "agent1@example.com", "hashedpassword", "Agent", "agent1" }
                });

            migrationBuilder.InsertData(
                table: "cst_ticket",
                columns: new[] { "Id", "AssignedToUserId", "CreatedAt", "CreatedByUserId", "Description", "Status", "Title", "UpdatedAt" },
                values: new object[] { new Guid("411c1cd0-2b3e-4ca3-b80a-8f4b683a43b4"), new Guid("afebbb4b-7f34-49e6-8e67-ce84cf8ad50a"), new DateTime(2026, 2, 15, 10, 46, 17, 211, DateTimeKind.Utc).AddTicks(1568), new Guid("29925bfe-256f-4152-801e-4e5157f76247"), "Issue with logging in", "Open", "Sample Ticket 1", new DateTime(2026, 2, 15, 10, 46, 17, 211, DateTimeKind.Utc).AddTicks(1568) });

            migrationBuilder.InsertData(
                table: "cst_ticketcomment",
                columns: new[] { "Id", "CommentText", "CreatedAt", "TicketId", "UserId" },
                values: new object[] { new Guid("442f0c84-c264-41ce-94c5-6fc9819a008b"), "We are looking into this issue.", new DateTime(2026, 2, 15, 10, 46, 17, 211, DateTimeKind.Utc).AddTicks(1595), new Guid("411c1cd0-2b3e-4ca3-b80a-8f4b683a43b4"), new Guid("afebbb4b-7f34-49e6-8e67-ce84cf8ad50a") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "cst_ticketcomment",
                keyColumn: "Id",
                keyValue: new Guid("442f0c84-c264-41ce-94c5-6fc9819a008b"));

            migrationBuilder.DeleteData(
                table: "cst_ticket",
                keyColumn: "Id",
                keyValue: new Guid("411c1cd0-2b3e-4ca3-b80a-8f4b683a43b4"));

            migrationBuilder.DeleteData(
                table: "cst_user",
                keyColumn: "Id",
                keyValue: new Guid("29925bfe-256f-4152-801e-4e5157f76247"));

            migrationBuilder.DeleteData(
                table: "cst_user",
                keyColumn: "Id",
                keyValue: new Guid("afebbb4b-7f34-49e6-8e67-ce84cf8ad50a"));
        }
    }
}
