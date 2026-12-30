using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using ViwePortfolioApp.Core.Services;

namespace ViwePortfolioApp.Test.Services
{
    public class PortfolioProjectServiceTests
    {
        private readonly PortfolioProjectService _service = new();

        [Fact]
        public void GetAll_ReturnProjectsWithUnitSlugs()
        {
            var projects = _service.GetAll();
            Assert.NotEmpty(projects);

            Assert.Equal(
                projects.Count,
                projects.Select(p => p.Slug)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count()
                );
        }

        //
        [Fact]
        public void GetFeatured_ReturnOnlyFeaturedProjects()
        {
            // Arrange
            var projects = _service.GetFeatured();

            Assert.NotEmpty(projects);


            Assert.All(projects, project =>
            {
                Assert.True(project.IsFeatured);
            });

            Assert.Equal(_service.GetAll().Count(p => p.IsFeatured),
                projects.Count);
        }

        [Theory]
        [InlineData("CABLEWAY-TELEMETRY")]
        [InlineData("cableway-telemetry")]

        public void GetBySlug_ReturnProjectWithMatchingSlug(string slug)
        {
            var project = _service.GetBySlug(slug);
            Assert.NotNull(project);
            Assert.Equal(slug, project.Slug, ignoreCase: true);
        }

        [Fact]

        public void GetBySlug_ReturnNullForNonExistingSlug()
        {
            var project = _service.GetBySlug("Invalid-project-slug");
            Assert.Null(project);
        }

    }
}
