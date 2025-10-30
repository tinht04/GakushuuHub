using Autofac;
using GakushūHub.Application.Interfaces;
using GakushūHub.Infrastructure.Services;
using GakushūHub.Infrastructure.ThirdParty;
using Microsoft.Extensions.Configuration;

namespace GakushūHub.Infrastructure.DI
{
    public class InfrastructureModule : Module
    {
        private readonly IConfiguration _configuration;

        public InfrastructureModule(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void Load(ContainerBuilder builder)
        {
            // Register repositories and services used by the application
            builder.RegisterType<InMemoryUserRepository>().As<IUserRepository>().InstancePerLifetimeScope();
            builder.RegisterType<InMemoryUnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
            builder.RegisterType<ThirdPartyClient>().As<IThirdPartyClient>().SingleInstance();

            // Register application services (concrete implementation type is in App project)
            builder.RegisterAssemblyTypes(typeof(GakushūHub.Application.Services.UserService).Assembly)
                .Where(t => t.Name.EndsWith("Service"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}
