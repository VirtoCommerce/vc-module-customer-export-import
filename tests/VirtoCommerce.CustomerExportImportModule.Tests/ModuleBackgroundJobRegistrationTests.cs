using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VirtoCommerce.CustomerExportImportModule.Web;
using VirtoCommerce.CustomerExportImportModule.Web.BackgroundJobs;
using VirtoCommerce.Platform.Core.Jobs;
using Xunit;

namespace VirtoCommerce.CustomerExportImportModule.Tests
{
    [Trait("Category", "CI")]
    public class ModuleBackgroundJobRegistrationTests
    {
        // Export/import jobs need a payload only their controllers build, so they must not be offered for a manual run.
        [Theory]
        [InlineData(typeof(ExportJob))]
        [InlineData(typeof(ImportJob))]
        public void Initialize_RegistersExportImportJobs_AsNotTriggerable(System.Type jobType)
        {
            // Arrange
            var services = new ServiceCollection();
            var module = new Module { Configuration = new ConfigurationBuilder().Build() };

            // Act
            module.Initialize(services);

            // Assert
            var descriptor = services
                .Where(x => x.ServiceType == typeof(BackgroundJobDescriptor))
                .Select(x => x.ImplementationInstance)
                .OfType<BackgroundJobDescriptor>()
                .Single(x => x.HandlerType == jobType.AssemblyQualifiedName);

            Assert.False(descriptor.Triggerable);
        }
    }
}
