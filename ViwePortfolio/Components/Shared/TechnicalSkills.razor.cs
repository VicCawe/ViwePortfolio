namespace ViwePortfolio.Components.Shared;

public partial class TechnicalSkills
{
    private sealed record SkillGroup(
        string Title,
        IReadOnlyList<string> Skills);

    private static readonly IReadOnlyList<SkillGroup> _skillGroups =
        new[]
        {
            new SkillGroup(
                "Backend Development",
                new[]
                {
                    "C#",
                    "ASP.NET Core",
                    "Web API",
                    "LINQ"
                }),

            new SkillGroup(
                "Frontend Development",
                new[]
                {
                    "Blazor",
                    "Razor Pages",
                    "MVC",
                    "HTML",
                    "CSS",
                    "Bootstrap",
                    "MudBlazor"
                }),

            new SkillGroup(
                "Database & Data Access",
                new[]
                {
                    "SQL Server",
                    "Dapper",
                    "Entity Framework Core",
                    "Stored Procedures"
                }),

            new SkillGroup(
                "Networking & System Integration",
                new[]
                {
                    "TCP/IP",
                    "REST APIs",
                    "POS Integration",
                    "CSV Data Processing"
                }),

            new SkillGroup(
                "System Design",
                new[]
                {
                    "Requirements Analysis",
                    "SDLC",
                    "Database Modeling",
                    "Figma",
                    "UML & ERD"
                }),

            new SkillGroup(
                "Development & Deployment",
                new[]
                {
                    "Visual Studio",
                    "Git",
                    "GitHub",
                    "Postman",
                    "IIS"
                })
        };

    private static readonly string[] _developingSkills =
    {
        "xUnit & Automated Testing",
        "CI/CD",
        "GitHub Actions",
        "Docker",
        "Azure",
        "Observability",
        "Application Security",
        "Concurrency & Resilience"
    };
}