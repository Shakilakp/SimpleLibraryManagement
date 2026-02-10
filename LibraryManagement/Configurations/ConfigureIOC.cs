using Autofac;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Persistence.BaseRepository;
using LibraryManagement.Persistence.Contexts;
using LibraryManagement.PersistenceContract.BaseContract;

namespace LibraryManagement.Api.Configurations
{
    public class ConfigureIOC : Module
    {
        private IConfiguration _configuration;
        public ConfigureIOC(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterGeneric(typeof(GenericRepository<>)).As(typeof(IGenericRepository<>)).InstancePerLifetimeScope();
            var repositoryAssembly = typeof(GenericRepository<>).Assembly;
            builder.RegisterAssemblyTypes(repositoryAssembly)
                   .Where(t => t.Name.EndsWith("Repository"))
                   .AsImplementedInterfaces().InstancePerLifetimeScope();

            var options = new DbContextOptionsBuilder<BaseDbContext>()
                .UseSqlServer(_configuration.GetConnectionString("DefaultConnection"))
                     .EnableServiceProviderCaching()
                     .EnableSensitiveDataLogging()
                     .EnableDetailedErrors()
                           .Options;

            builder.RegisterType<ApplicationDbContext>()
           .AsSelf().InstancePerLifetimeScope()
            .WithParameter("options", options);

            builder.RegisterType<HttpContextAccessor>()
           .As<IHttpContextAccessor>()
           .AsImplementedInterfaces().SingleInstance();


            builder.Register(_ =>
            {
                var services = new ServiceCollection();
                services.AddHttpClient();
                var provider = services.BuildServiceProvider();
                return provider.GetRequiredService<IHttpClientFactory>();
            });
        }
    }
}

