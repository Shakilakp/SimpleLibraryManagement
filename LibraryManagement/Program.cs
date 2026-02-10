using Autofac;
using Autofac.Extensions.DependencyInjection;
using LibraryManagement.Api.Configurations;
using LibraryManagement.CommandHandler.Base;
using LibraryManagement.Persistence.Contexts;
using LibraryManagement.QueryHandler.Base;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Autofac DI
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterModule(new ConfigureIOC(builder.Configuration));
    });

// Register services
builder.Services.AddWebAPIServices(builder.Configuration);

// Add authentication (configure as needed)
builder.Services.AddAuthentication();

// Register MediatR handlers
builder.Services.AddMediatR(cng => cng.RegisterServicesFromAssembly(typeof(BaseCommandHandler<,>).GetTypeInfo().Assembly));
builder.Services.AddMediatR(cng => cng.RegisterServicesFromAssembly(typeof(BaseQueryHandler<,>).GetTypeInfo().Assembly));


// Build app
var app = builder.Build();

// This ensures the database and tables are created automatically
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    // Retry logic: Try 5 times with a 5-second pause
    for (int i = 0; i < 5; i++)
    {
        try
        {
            bool created = context.Database.EnsureCreated();
            if (created)
            {
                logger.LogInformation("Database and Schema created successfully!"); logger.LogInformation("Database migrated successfully!");
                break; // Success! Exit the loop.
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning($"Database not ready yet (Attempt {i + 1}/5). Waiting...");
            System.Threading.Thread.Sleep(5000); // Wait 5 seconds
            if (i == 4) logger.LogError(ex, "Could not migrate database after 5 attempts.");
        }
    }
}

// Middleware
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    c.RoutePrefix = string.Empty;
});

app.MapHealthChecks("/health");
app.UseCors();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Optional HSTS
LibraryManagement.Api.AppExtensions.ApplicationBuilderExtensions.UseHsts(app, builder.Environment.IsDevelopment());

// Optional: auto-launch browser in dev
//if (app.Environment.IsDevelopment())
//{
//    Process.Start(new ProcessStartInfo
//    {
//        FileName = "http://localhost:5072",
//        UseShellExecute = true
//    });
//}

app.Run();
