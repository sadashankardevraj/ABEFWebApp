using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ABEFWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class CapitalizeResourceSummaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 2,
                column: "Summary",
                value: "A short guide to using Approach, Deployment, Results and Improvement on one item.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 3,
                column: "Summary",
                value: "Practical tips for exploring Category 1 with your team.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 4,
                column: "Summary",
                value: "How benchmarking resources can support improvement planning.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 5,
                column: "Summary",
                value: "A short webinar on understanding customer and stakeholder value.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 6,
                column: "Summary",
                value: "Turning direction into practical plans and goals.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 7,
                column: "Summary",
                value: "A printable checklist for reviewing workforce capability.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 8,
                column: "Summary",
                value: "Teaching notes for introducing the framework to learners.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 9,
                column: "Summary",
                value: "How one organisation improved a key process using ADRI.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 10,
                column: "Summary",
                value: "Using better data and knowledge to guide decisions.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 11,
                column: "Summary",
                value: "A simple template to plan a first organisational self-assessment.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 12,
                column: "Summary",
                value: "A worksheet for reviewing results and sustainable performance.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 2,
                column: "Summary",
                value: "a short guide to using Approach, Deployment, Results and Improvement on one item.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 3,
                column: "Summary",
                value: "practical tips for exploring Category 1 with your team.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 4,
                column: "Summary",
                value: "how benchmarking resources can support improvement planning.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 5,
                column: "Summary",
                value: "a short webinar on understanding customer and stakeholder value.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 6,
                column: "Summary",
                value: "turning direction into practical plans and goals.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 7,
                column: "Summary",
                value: "a printable checklist for reviewing workforce capability.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 8,
                column: "Summary",
                value: "teaching notes for introducing the framework to learners.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 9,
                column: "Summary",
                value: "how one organisation improved a key process using ADRI.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 10,
                column: "Summary",
                value: "using better data and knowledge to guide decisions.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 11,
                column: "Summary",
                value: "a simple template to plan a first organisational self-assessment.");

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 12,
                column: "Summary",
                value: "a worksheet for reviewing results and sustainable performance.");
        }
    }
}
