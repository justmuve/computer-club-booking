using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        // Создание ролей
        string[] roles = { "Администратор", "Менеджер", "Клиент" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Создание администратора
        const string adminEmail = "admin@clubnet.ru";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Администратор",
                LastName = "Системный",
                City = "Москва",
                PhoneNumber = "+7 (495) 000-00-01"
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Администратор");
        }

        // Создание менеджера
        const string managerEmail = "manager@clubnet.ru";
        if (await userManager.FindByEmailAsync(managerEmail) == null)
        {
            var manager = new ApplicationUser
            {
                UserName = managerEmail,
                Email = managerEmail,
                EmailConfirmed = true,
                FirstName = "Иван",
                LastName = "Петров",
                City = "Москва",
                PhoneNumber = "+7 (495) 000-00-02"
            };
            var result = await userManager.CreateAsync(manager, "Manager@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(manager, "Менеджер");
        }

        // Создание клиента
        const string clientEmail = "client@clubnet.ru";
        if (await userManager.FindByEmailAsync(clientEmail) == null)
        {
            var client = new ApplicationUser
            {
                UserName = clientEmail,
                Email = clientEmail,
                EmailConfirmed = true,
                FirstName = "Сергей",
                LastName = "Иванов",
                City = "Москва",
                DateOfBirth = new DateOnly(1995, 5, 15),
                PhoneNumber = "+7 (495) 000-00-03"
            };
            var result = await userManager.CreateAsync(client, "Client@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(client, "Клиент");
        }

        // Создание клубов
        if (!await context.Clubs.AnyAsync())
        {
            var clubs = new List<Club>
            {
                new Club
                {
                    Name = "ClubNet Центр",
                    Address = "ул. Тверская, 12",
                    City = "Москва",
                    PhoneNumber = "+7 (495) 123-45-67",
                    Email = "center@clubnet.ru",
                    Description = "Flagship клуб в центре Москвы с топовым оборудованием",
                    OpenTime = new TimeOnly(9, 0),
                    CloseTime = new TimeOnly(3, 0),
                    IsActive = true
                },
                new Club
                {
                    Name = "ClubNet Север",
                    Address = "Ленинградский пр-т, 45",
                    City = "Москва",
                    PhoneNumber = "+7 (495) 234-56-78",
                    Email = "north@clubnet.ru",
                    Description = "Уютный клуб на севере Москвы",
                    OpenTime = new TimeOnly(10, 0),
                    CloseTime = new TimeOnly(23, 0),
                    IsActive = true
                },
                new Club
                {
                    Name = "ClubNet Питер",
                    Address = "Невский пр-т, 78",
                    City = "Санкт-Петербург",
                    PhoneNumber = "+7 (812) 345-67-89",
                    Email = "spb@clubnet.ru",
                    Description = "Лучший клуб Санкт-Петербурга",
                    OpenTime = new TimeOnly(9, 0),
                    CloseTime = new TimeOnly(2, 0),
                    IsActive = true
                }
            };
            await context.Clubs.AddRangeAsync(clubs);
            await context.SaveChangesAsync();
        }

        // Создание тарифов
        if (!await context.Tariffs.AnyAsync())
        {
            var tariffs = new List<Tariff>
            {
                new Tariff
                {
                    Name = "Дневной",
                    Description = "Стандартный дневной тариф (09:00 - 20:00)",
                    HourlyRate = 150,
                    TariffType = TariffType.Day,
                    MinHours = 1,
                    MaxHours = 12,
                    IsActive = true
                },
                new Tariff
                {
                    Name = "Ночной",
                    Description = "Ночной тариф со скидкой (20:00 - 09:00)",
                    HourlyRate = 100,
                    TariffType = TariffType.Night,
                    MinHours = 2,
                    MaxHours = 10,
                    IsActive = true
                },
                new Tariff
                {
                    Name = "Выходной",
                    Description = "Специальный тариф на выходные дни",
                    HourlyRate = 120,
                    TariffType = TariffType.Weekend,
                    MinHours = 1,
                    MaxHours = 12,
                    IsActive = true
                },
                new Tariff
                {
                    Name = "VIP",
                    Description = "Премиум тариф с доступом к VIP-зоне",
                    HourlyRate = 300,
                    TariffType = TariffType.Day,
                    MinHours = 1,
                    MaxHours = 8,
                    IsActive = true
                }
            };
            await context.Tariffs.AddRangeAsync(tariffs);
            await context.SaveChangesAsync();
        }

        // Создание компьютеров
        if (!await context.Computers.AnyAsync())
        {
            var clubs = await context.Clubs.ToListAsync();
            var computers = new List<Computer>();

            foreach (var club in clubs)
            {
                for (int i = 1; i <= 5; i++)
                {
                    var type = i <= 2 ? ComputerType.Standard : (i == 3 ? ComputerType.Gaming : ComputerType.Vip);
                    computers.Add(new Computer
                    {
                        ClubId = club.Id,
                        Number = i,
                        Name = $"Место №{i}",
                        ComputerType = type,
                        Description = type == ComputerType.Standard
                            ? "Intel Core i5, 16GB RAM, GTX 1660"
                            : type == ComputerType.Gaming
                            ? "Intel Core i9, 32GB RAM, RTX 4070"
                            : "AMD Ryzen 9, 64GB RAM, RTX 4090",
                        HourlyRate = type == ComputerType.Standard ? 150 : type == ComputerType.Gaming ? 200 : 300,
                        IsAvailable = true
                    });
                }
            }
            await context.Computers.AddRangeAsync(computers);
            await context.SaveChangesAsync();
        }
    }
}
