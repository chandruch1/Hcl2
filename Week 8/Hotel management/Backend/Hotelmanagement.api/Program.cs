using Scalar.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Hotelmanagement.api.Data;
using Hotelmanagement.api.Seeders;
using Microsoft.AspNetCore.Components.RenderTree;
using Hotelmanagement.api.Services.Interfaces;
using Hotelmanagement.api.Services.Services;
using Hotelmanagement.api.Repositories.Interfaces;
using Hotelmanagement.api.Repositories.Repositories;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

//DataBase connection
builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

//* Dependenct Injection
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthRepo, AuthRepo>();
builder.Services.AddScoped<IJwtService, JwtServices>();
builder.Services.AddScoped<IHotelRepo, HotelRepo>();
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();

//* Register controllers
builder.Services.AddControllers();

//! routes register
builder.Services.AddCors(option =>
    option.AddPolicy("AngularPolicy", policy =>
    policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()));

// ! JWT key must be kept secret
// ! Never commit production secrets to GitHub

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing");

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

// Register Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        ),
        // Remove the default 5-minute expiry tolerance
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();


builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["BearerAuth"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT token"
            };

        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Seeder
await AdminSeeder.SeedAsync(app.Services);


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options
            .AddPreferredSecuritySchemes("BearerAuth");
    });
}

// CORS first
app.UseCors("AngularPolicy");


// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();