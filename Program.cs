using HeatExchangeWeb.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HeatExchangeWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Подключение MVC
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<HeatExchangeService>();

// Подключение базы данных SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Настройка системы регистрации и авторизации
builder.Services
    .AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;

        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Подключение страниц Identity
builder.Services.AddRazorPages();

var app = builder.Build();

// Настройка обработки запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Авторизация и аутентификация
app.UseAuthentication();
app.UseAuthorization();

// Маршрутизация MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculation}/{action=Index}/{id?}"
);

// Маршрутизация страниц Identity
app.MapRazorPages();

app.Run();
