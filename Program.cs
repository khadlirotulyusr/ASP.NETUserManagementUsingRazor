using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserManagementUsingRazor.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
//builder.Services.AddDbContext<UserManagementUsingRazorContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("UserManagementUsingRazorContext") ?? throw new InvalidOperationException("Connection string 'UserManagementUsingRazorContext' not found.")));

builder.Services.AddHttpClient("MyAPI", client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/api/");
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
