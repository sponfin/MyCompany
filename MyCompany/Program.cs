using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MyCompany.Domain;
using MyCompany.Domain.Repositories.Abstract;
using MyCompany.Domain.Repositories.EntityFramework;
using MyCompany.Infrastructure;
using Serilog;

namespace MyCompany
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        
            // подключаем в конфигурацию файл appsettings.json
            IConfigurationBuilder configBuild = new ConfigurationBuilder()
                .SetBasePath(builder.Environment.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            //Оборачиваем секцию Project в объектную форму для удобсвта
            IConfiguration configuration = configBuild.Build();
            AppConfig config = configuration.GetSection("Project").Get<AppConfig>()!; //! - указание коипилятору, что секция Project и конфиг файл appsettings.json подгрузился на шаше выше

            //подключаем контекст БД
            builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(config.Database.ConnectionString)
                            .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));


            builder.Services.AddTransient<IServiceCategoriesRepository, EFServiceCategoriesRepository>(); // для DI контейнера связываем интерфейс и метод, который его реализует
            builder.Services.AddTransient<IServicesRepository, EFServicesRepository>(); // AddTransient регистрирует сервис таким образом, что каждый раз, когда запрашивается экземпляр сервиса, создаётся новый экземпляр класса реализации в рамках одного HTTP зароса. Это подходит для лёгких объектов, которые не хранят состояния или имеют короткие жизненные циклы.
            builder.Services.AddTransient<DataManager>(); //DataManager завязываем на самого себя



            //настраиваем Identity систему
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireDigit = false;
                
            }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            //настраиваем Auth cookie
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "myCompanyAuth";
                options.Cookie.HttpOnly = true;
                options.LoginPath = "/account/login";
                options.AccessDeniedPath = "/admin/accessdenied";
                options.SlidingExpiration = true;
            });
            
            //Подключаем функционал контроллеров
            builder.Services.AddControllersWithViews();

            builder.Host.UseSerilog((context, configuration)=>configuration.ReadFrom.Configuration(context.Configuration));

            //Собираем конфигурацию
            WebApplication app = builder.Build();

            //! Порядок слежования Middleware очень важен, они будут выполняться согласно нему 

            app.UseSerilogRequestLogging();

            //Подключаем обработку исключений
            if(app.Environment.IsDevelopment())
                app.UseDeveloperExceptionPage();

            //Подключаем использоване статичных файлов
            app.UseStaticFiles();

            //Подключаем систему маршрутизации
            app.UseRouting();

            //подкдючаем аутентификацию т авторизацию
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();

            //Регистрируем нужные маршруты
            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
