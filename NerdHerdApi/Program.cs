using Microsoft.AspNetCore.Identity;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Extensions;
using NerdHerdApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
PersistenceServiceCollectionExtension.AddPersistence(builder.Services, builder.Configuration);

builder.Services.AddIdentity<Nerd, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.SignIn.RequireConfirmedEmail = true;
}).AddDefaultTokenProviders().AddEntityFrameworkStores<INerdHerdDbContextBase>();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
