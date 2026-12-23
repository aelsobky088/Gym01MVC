using Gym01.Entities.Identity;
using Gym01.MailHelpers;
using Gym01.Profiles;
using Gym01.Repositories.Classes;
using Gym01.Repositories.Interfaces;
using Gym01.Services.Classes;
using Gym01.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gym01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            //Registration for PlanRepository
            //builder.Services.AddSingleton<IPlanRepository, PlanRepository>(); //create one object for the project lifetime and all requests take the same object but in reference (request will be shared between all users)
           
            //builder.Services.AddTransient<IPlanRepository, PlanRepository>();//create new object every request
            
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();//default // create an object per request / if in same request again it will not create a new object, it will give a reference from the same object
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();//default // create an object per request / if in same request again it will not create a new object, it will give a reference from the same object
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); 
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IMailService, MailService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6; //by default
                options.Lockout.MaxFailedAccessAttempts = 5; //by default
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); //by default
            }).AddEntityFrameworkStores<GymDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(2);
            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login"; //by default
                options.AccessDeniedPath = "/Account/AccessDenied";
            });


            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();

            

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            //this will merge between app settings development and user secrets


            //builder.Services.AddKeyedScoped<IPlanRepository, PlanRepository>("Regular");
            //builder.Services.AddKeyedScoped<IPlanRepository, TempPlanRepo>("Temp");


            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
