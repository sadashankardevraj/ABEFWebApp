using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ABEFWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSampleText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "a short guide to using Approach, Deployment, Results and Improvement on one item.", "Getting started with ADRI" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "practical tips for exploring Category 1 with your team.", "Leadership category walkthrough" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "how benchmarking resources can support improvement planning.", "BPIR overview for members" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "a short webinar on understanding customer and stakeholder value.", "Customer value webinar recording" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "turning direction into practical plans and goals.", "Strategy and planning webinar" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "a printable checklist for reviewing workforce capability.", "People capability checklist" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "teaching notes for introducing the framework to learners.", "Education pack – ABEF basics" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "how one organisation improved a key process using ADRI.", "Case study – process improvement" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "using better data and knowledge to guide decisions.", "Case study – information for decisions" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "a simple template to plan a first organisational self-assessment.", "Self-assessment planning template" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "a worksheet for reviewing results and sustainable performance.", "Results review worksheet" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: a short guide to using Approach, Deployment, Results and Improvement on one item.", "Sample: Getting started with ADRI" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: practical tips for exploring Category 1 with your team.", "Sample: Leadership category walkthrough" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: how benchmarking resources can support improvement planning.", "Sample: BPIR overview for members" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: a short webinar on understanding customer and stakeholder value.", "Sample: Customer value webinar recording" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: turning direction into practical plans and goals.", "Sample: Strategy and planning webinar" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: a printable checklist for reviewing workforce capability.", "Sample: People capability checklist" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: teaching notes for introducing the framework to learners.", "Sample: Education pack – ABEF basics" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: how one organisation improved a key process using ADRI.", "Sample: Case study – process improvement" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: using better data and knowledge to guide decisions.", "Sample: Case study – information for decisions" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: a simple template to plan a first organisational self-assessment.", "Sample: Self-assessment planning template" });

            migrationBuilder.UpdateData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Summary", "Title" },
                values: new object[] { "Sample content: a worksheet for reviewing results and sustainable performance.", "Sample: Results review worksheet" });
        }
    }
}
