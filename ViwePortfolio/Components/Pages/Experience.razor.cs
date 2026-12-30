namespace ViwePortfolioApp.Components.Pages;

public partial class Experience
{
    private static readonly string[] _responsibilities =
    {
        "Gather and analyse business requirements with stakeholders.",

        "Design application architectures, database structures and system workflows.",

        "Develop and maintain internal business applications using the .NET ecosystem.",

        "Implement REST APIs, system integrations and network-connected data collection solutions.",

        "Manage source control, software testing, troubleshooting and application maintenance.",

        "Deploy and maintain applications in Windows and IIS environments."
    };

    private sealed record Contribution(
        string Title,
        string Description);

    private static readonly Contribution[] _contributions =
    {
        new Contribution(
            "Cableway Telemetry System",
            "Implemented TCP-based data collection, multiple network connections, automatic reconnection and SQL Server persistence."),

        new Contribution(
            "Voucher Management System",
            "Developed voucher management functionality and REST API integration for point-of-sale redemption."),

        new Contribution(
            "HR Dashboard System",
            "Designed workforce data models, employee reporting and bulk data import workflows."),

        new Contribution(
            "Utility Management System",
            "Developed resource monitoring functionality, meter management and historical consumption reporting.")
    };
}