using LibraryManagement.SharedData.Exceptions;

namespace LibraryManagement.Api.AppExtensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void UseHsts(this IApplicationBuilder app, bool isEnvInDev)
        {
            TEntityNullException.NotNull(app, nameof(app));
            if (!isEnvInDev)
                app.UseHsts();
        }
    }
}
