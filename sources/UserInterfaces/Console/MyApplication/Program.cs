using DataAccesLibrary;
using log4net.Config;
using Microsoft.EntityFrameworkCore;
using MyApplication;

XmlConfigurator.Configure(new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));
var options = ApplicationOptions.Load(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

using (var context = EducationalSystemContextFactory.Create(options.ConnectionString))
{
    context.Database.Migrate();
    new Demo(context, options.Academic).SeedIfEmpty();
}

// A second context proves that the reports use the data read back from the database.
using (var context = EducationalSystemContextFactory.Create(options.ConnectionString))
{
    new Demo(context, options.Academic).PrintReports();
}
