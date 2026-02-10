using Autofac;
using MediatR;
using System.Reflection;

namespace LibraryManagement.Api.Configurations
{
    public class ConfigureMediator : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(IMediator).GetTypeInfo().Assembly)
                .AsImplementedInterfaces();

        }
    }
}
