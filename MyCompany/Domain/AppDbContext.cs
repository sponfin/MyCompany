using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyCompany.Domain.Entities;

namespace MyCompany.Domain

{
    // Контекст Базы даннных
    public class AppDbContext: IdentityDbContext<IdentityUser>
    {
        public DbSet<ServiceCategory> ServiceCategories { get; set; } = null!; // ServiceCategories - название таблицы в БД, которая привязывается к сущности ServiceCategory
        public DbSet<Service> Services { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            string adminName = "admin";
            string roleAdminId = "609E14C3-7B2E-413E-9D71-7FAA6005F706";
            string userAdminId = "FC81D694-D30F-4691-A0F0-83363EE10CFB";

            //Добавляем роль администартора БД
            builder.Entity<IdentityRole>().HasData(new IdentityRole()
            {
                Id = roleAdminId,
                Name = adminName,
                NormalizedName = adminName.ToUpper()
            });

            //Добавляем нового IdentityUser
            builder.Entity<IdentityUser>().HasData(new IdentityUser()
            {
                Id = userAdminId,
                UserName = adminName,
                NormalizedUserName = adminName.ToUpper(),
                Email = "admin@admin.ru",
                NormalizedEmail = "admin@admin.ru",
                EmailConfirmed = true,
                PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(new IdentityUser(), adminName),
                SecurityStamp = string.Empty,// string.Empty — специальное статическое свойство типа string, представляющее собой пустую строку (""). Эта запись предпочтительнее обычного написания "", потому что она повышает читаемость и производительность кода (за счёт уменьшения выделения памяти для пустой строки).
                PhoneNumberConfirmed = true

            });

            // Определяем админа в соответсвующую роль
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>()
            {
                RoleId = roleAdminId,
                UserId = userAdminId         
            });
        }
    }
}
