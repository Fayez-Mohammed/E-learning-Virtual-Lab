using Base.API.Authorization;
using Base.API.Filters;
using Base.API.MiddleWare;
using Base.API.Services;
using Base.DAL.Contexts;
using Base.DAL.Models.BaseModels;
using Base.DAL.Seeding;
using Base.Services.HangFireJobs;
using Base.Services.Implementations;
using Base.Shared.Responses.Exceptions;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using TimeZoneConverter;
using Base.API.Controllers;
internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            WebRootPath = "wwwroot" 
        });

        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddApplicationServices(builder.Configuration);

                    builder.Services.AddEndpointsApiExplorer();

                    builder.Services.AddSwaggerGen();


        var app = builder.Build();

        #region Seeding
        // 💡 تنفيذ التهيئة الأولية للبيانات عند بدء التشغيل
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            var LoggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                //await StoreContextSeeding.SeedAsync(dbContext);
                var dbContext = services.GetRequiredService<AppDbContext>();
                await dbContext.Database.MigrateAsync();//Apply Migration

                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                await IdentitySeeder.SeedAdminAsync(userManager, roleManager);
                //await IdentitySeeder.SeedDataAsync(dbContext);

            }
            catch (Exception ex)
            {
                var logger = LoggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "an error occured during apply Migration");
            }
        }
        #endregion
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.RoutePrefix = string.Empty;

            options.SwaggerEndpoint("/swagger/v1/swagger.json", "EduGate API V1");
        });
        app.UseMiddleware<TokenBlacklistMiddleware>();

        app.UseStaticFiles();

        app.UseHttpsRedirection();

        app.UseCors("DefaultCorsPolicy");

        app.UseResponseCompression();

        app.UseResponseCaching();
        app.UseRouting();

        app.UseAuthentication();

        app.UseAuthorization();

        app.UseMiddleware<ErrorHandlingMiddleware>();

        app.UseMiddleware<SuccessResponseMiddleware>();



        

        app.MapControllers();
        app.MapHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[] { new AllowAllDashboardAuthorizationFilter() }
        });

        var cairoTimeZone = TZConvert.GetTimeZoneInfo("Africa/Cairo");

        RecurringJob.AddOrUpdate<CleanupBlacklistedTokensService>(
            "CleanupBlacklistedTokens",
            job => job.ExecuteAsync(),
            Cron.Hourly, 
            new RecurringJobOptions
            {
                TimeZone = cairoTimeZone
            }
        );
        app.MapFallback(async context =>
        {
            throw new NotFoundException("The requested endpoint does not exist.");
        });

     
        app.Run();
    }
}