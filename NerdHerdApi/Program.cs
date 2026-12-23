using Microsoft.AspNetCore.Identity;
using NerdHerdApi.Data.Configurations;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Extensions;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Implementations;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddExceptionHandler<GlobalExceptionHandlerService>();
builder.Services.AddProblemDetails();

PersistenceServiceCollectionExtension.AddPersistence(builder.Services, builder.Configuration);

builder
    .Services.AddIdentity<Nerd, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = true;
        options.SignIn.RequireConfirmedEmail = true;
    })
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<INerdHerdDbContextBase>();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddSingleton(sp =>
    builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>()!
);

builder.Services.AddSingleton(sp =>
    builder.Configuration.GetSection("Cloudinary").Get<CloudinarySettings>()!
);

builder.Services.AddSingleton(sp => new DefaultImagesSettings("wwwroot/images"));

builder.Services.AddEmbeddingGenerator(
    new OllamaApiClient(new Uri("http://localhost:11434/"), "nomic-embed-text")
);

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICurrentNerdService, CurrentNerdService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IImageCDNService, CloudinaryImageCDNService>();
builder.Services.AddScoped<IModerationAPIService, ModerationAPIService>();
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
