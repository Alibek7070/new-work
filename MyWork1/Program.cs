using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MyWork1.BLL.Mapping;
using MyWork1.BLL.Services;
using MyWork1.BLL.Services.IServices;
using MyWork1.DAL.Contexts;
using MyWork1.DAL.Entities;
using MyWork1.DAL.Enum;
using MyWork1.DAL.Repositories;
using MyWork1.DAL.Repositories.IRepositories;
using System.Data;
using System.Text;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddAuthorization();

        //builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IBookService, BookService>();

        builder.Services.AddScoped<IBookRepo, BookRepo>();
        //builder.Services.AddScoped<IUserService, UserService>();

        builder.Services.AddDbContext<AppDbContext>(option =>
        option.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddAutoMapper(cfg =>
        cfg.AddProfile<AutoMapping>());


        //builder.Services.AddSwaggerGen(c =>
        //{
        //    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MyWorkDb", Version = "v1" });

        //    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        //    {
        //        Name = "Authorization",
        //        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        //        In = ParameterLocation.Header,
        //        Type = SecuritySchemeType.ApiKey
        //    });

        //    c.AddSecurityRequirement(new OpenApiSecurityRequirement
        //    {
        //{
        //    new OpenApiSecurityScheme
        //    {
        //        Reference = new OpenApiReference
        //        {
        //            Type = ReferenceType.SecurityScheme,
        //            Id = "Bearer"
        //        }
        //    },
        //    new string[] { }
        //}
        //    });
        //});

        //async Task SeedAdminAsync(WebApplication app)
        //{
        //    using var scope = app.Services.CreateScope();
        //    var services = scope.ServiceProvider;
        //    var context = services.GetRequiredService<AppDbContext>();

        //    await context.Database.MigrateAsync();

        //    var adminEmail = "work@gmail.com";
        //    if (!await context.Users.AnyAsync(u => u.Email == adminEmail))
        //    {
        //        var admin = new User
        //        {
        //            FirstName = "Abdulla",
        //            LastName = "Turayev",
        //            Role = Role.Admin,
        //            Email = adminEmail,
        //            UserName = "AbdullaTurayev",
        //            Password = BCrypt.Net.BCrypt.HashPassword("0772")
        //        };

        //        context.Users.Add(admin);
        //        await context.SaveChangesAsync();
        //    }
        //}

        //builder.Services.AddAuthentication(options =>
        //{
        //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        //})
        //    .AddJwtBearer(options =>
        //    {
        //        options.TokenValidationParameters = new TokenValidationParameters()
        //        {
        //            ValidateIssuer = true,
        //            ValidateAudience = false,
        //            ValidateLifetime = true,
        //            ValidateIssuerSigningKey = true,
        //            ValidIssuer = builder.Configuration["Jwt:Issuer"],
        //            ValidAudience = builder.Configuration["Jwt:Audience"],
        //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        //            ClockSkew = TimeSpan.Zero
        //        };
        //    });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseHttpsRedirection();

        app.UseAuthorization();

        //await SeedAdminAsync(app);
        app.MapControllers();

        app.Run();
    }
}