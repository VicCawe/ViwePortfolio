using System;
using System.Collections.Generic;
using System.Text;
using ViwePortfolioApp.Core.Enums;

namespace ViwePortfolioApp.Core.Models
{
    public class PortfolioProject
    {
        public required string Slung { get; init; }
        public required string Title { get; init; }
        public required string Description { get; init; }
        public required ProjectCategory Category { get; init; }
        public ProjectStatus Status { get; init; }
        public bool isFeatured { get; init; }
        public IReadOnlyList<string> Technologies { get; init; } = Array.Empty<string>();
        public string? RepositoryUrl { get; init; }
        public string? DemoUrl { get; init; }

    }
}
