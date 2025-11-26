// Program.cs
using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.Helpers;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using CustomerTicketGeneration.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ====================== CONFIG ======================
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

// ====================== DB CONTEXT ======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ====================== IDENTITY ======================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ====================== JWT AUTH ======================
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? string.Empty;
var jwtIssuer = jwtSection["Issuer"];
var jwtAudience = jwtSection["Audience"];

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ClockSkew = TimeSpan.Zero
    };
});

// Add authorization explicitly
builder.Services.AddAuthorization();

// ====================== SERVICES & REPOS ======================
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// ====================== CORS (for local dev with Vite) ======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.WithOrigins("http://localhost:5173") // Vite dev server origin
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ====================== CONTROLLERS & SWAGGER ======================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    // OpenAPI metadata (must include Version)
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Customer Ticket Generation API",
        Version = "v1",
        Description = "Customer support ticketing system API",
        Contact = new OpenApiContact { Name = "Mathiii", Email = "you@example.com" }
    });

    // Cleaner declaration of bearer scheme and use the same object in requirement
    var bearerScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter 'Bearer' [space] and then your valid JWT token.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };

    c.AddSecurityDefinition("Bearer", bearerScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearerScheme, Array.Empty<string>() } });
});

var app = builder.Build();

// ====================== ROLE SEEDING (safe) ======================
// Wrap seeding in try/catch to avoid crashing swagger generation if DB not ready
try
{
    using (var scope = app.Services.CreateScope())
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roles = new[] { "Admin", "Support", "Customer" };
        foreach (var role in roles)
        {
            // synchronous check to avoid top-level await issues
            var exists = roleManager.RoleExistsAsync(role).GetAwaiter().GetResult();
            if (!exists)
                roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }
    }
}
catch (Exception ex)
{
    // Log to console but DO NOT throw — this prevents swagger.json from being an error page
    Console.WriteLine("Role seeding failed: " + ex.Message);
}

// ====================== PIPELINE ======================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CustomerTicketGeneration v1");
        // c.RoutePrefix = string.Empty; // uncomment to serve swagger at root
    });
}
else
{
    // still expose swagger even in non-dev if you want (optional)
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CustomerTicketGeneration v1"));
}

// Middleware order (important)
app.UseHttpsRedirection();
app.UseCors("DevCors");   // <-- CORS must be applied before auth if you need preflight + auth interactions
app.UseAuthentication();   // authentication BEFORE authorization
app.UseAuthorization();

app.MapControllers();

app.Run();
