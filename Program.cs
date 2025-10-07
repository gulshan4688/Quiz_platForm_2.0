<<<<<<< HEAD
﻿// Program.cs (minimal)
=======
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f
using Microsoft.EntityFrameworkCore;
using Quiz_platfrom.Data;

var builder = WebApplication.CreateBuilder(args);

<<<<<<< HEAD
builder.Services.AddControllersWithViews();

// DbContext (adjust connection string name/type as you already have)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnectionString")));

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // <<< IMPORTANT: UseSession before endpoints
=======
// Add services to the container.
builder.Services.AddControllersWithViews();
// Register DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnectionString")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
