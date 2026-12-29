using ViwePortfolioApp.Core.Enums;
using ViwePortfolioApp.Core.Interfaces;
using ViwePortfolioApp.Core.Models;

namespace ViwePortfolioApp.Core.Services;

public class PortfolioProjectService : IPortfolioProjectService
{
    private readonly IReadOnlyList<PortfolioProject> _projects =
        new List<PortfolioProject>
        {
            new PortfolioProject
            {
                Slug = "cableway-telemetry",
                Title = "Cableway Telemetry System",
                Description = "A network-based telemetry collection and monitoring system.",
                Category = ProjectCategory.Professional,
                Status = ProjectStatus.InDevelopment,
                IsFeatured = true,
                Technologies = Array.AsReadOnly(new[]
                {
                    "C#", "ASP.NET Core", "TCP/IP",
                    "SQL Server", "Dapper"
                })
            },

            new PortfolioProject
            {
                Slug = "hr-dashboard",
                Title = "HR Dashboard System",
                Description = "An employee management, workforce analytics and reporting application.",
                Category = ProjectCategory.Professional,
                Status = ProjectStatus.InDevelopment,
                IsFeatured = true,
                Technologies = Array.AsReadOnly(new[]
                {
                    "C#", "Blazor", "SQL Server",
                    "Dapper", "Stored Procedures"
                })
            },

            new PortfolioProject
            {
                Slug = "voucher-management",
                Title = "Voucher Management System",
                Description = "A voucher management and redemption system with POS API integration.",
                Category = ProjectCategory.Professional,
                IsFeatured = true,
                Technologies = Array.AsReadOnly(new[]
                {
                    "C#", "ASP.NET Core", "Web API",
                    "SQL Server", "Dapper"
                })
            },

            new PortfolioProject
            {
                Slug = "utility-management",
                Title = "Utility Management System",
                Description = "A resource consumption monitoring and historical reporting application.",
                Category = ProjectCategory.Professional,
                IsFeatured = true,
                Technologies = Array.AsReadOnly(new[]
                {
                    "C#", "Razor Pages", "SQL Server",
                    "Dapper", "Stored Procedures"
                })
            },

            new PortfolioProject
            {
                Slug = "developer-portfolio",
                Title = "Developer Portfolio",
                Description = "A responsive Blazor portfolio showcasing software engineering experience.",
                Category = ProjectCategory.Personal,
                Status = ProjectStatus.InDevelopment,
                IsFeatured = false,
                Technologies = Array.AsReadOnly(new[]
                {
                    "C#", "Blazor", "MudBlazor", "CSS"
                })
            }

        }.AsReadOnly();

    public IReadOnlyList<PortfolioProject> GetAll()
    {
        return _projects;
    }

    public IReadOnlyList<PortfolioProject> GetFeatured()
    {
        return _projects
            .Where(project => project.IsFeatured)
            .ToList()
            .AsReadOnly();
    }

    public PortfolioProject? GetBySlug(string slug)
    {
        return _projects.FirstOrDefault(project =>
            string.Equals(
                project.Slug,
                slug,
                StringComparison.OrdinalIgnoreCase));
    }
}