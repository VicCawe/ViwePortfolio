using System;
using System.Collections.Generic;
using System.Text;
using ViwePortfolioApp.Core.Models;

namespace ViwePortfolioApp.Core.Interfaces
{
    public interface IPortfolioProjectService
    {
        IReadOnlyList<PortfolioProject> GetAll();

        IReadOnlyList<PortfolioProject> GetFeatured();

        PortfolioProject? GetBySlug(string slug);
    }
}
