using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using WallyWombatsAdmin.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.Cookie.Name = "ww.admin";
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpClient("public");
builder.Services.AddDbContext<WWContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WWDbConnectionString")
        ?? throw new InvalidOperationException("Connection string 'WWDbConnectionString' not found.")));

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 20_000_000;
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 20_000_000;
});

var app = builder.Build();

try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<WWContext>();
    if (!db.Users.Any())
    {
        var user = new Users
        {
            FirstName = "Wally",
            LastName = "Admin",
            UserName = "admin",
            EmailAddress = "questions@wallywombats.com",
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        user.Password = Passwords.Hash(user, "admin@123");
        db.Users.Add(user);
        db.SaveChanges();
    }
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Admin could not prepare the staff login.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
