
using Diamond.API.Data;
using Diamond.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
// Configurar licencia de QuestPDF
QuestPDF.Settings.License = LicenseType.Community;
// Registrar los controladores
builder.Services.AddControllers();

// Habilitar OpenAPI
builder.Services.AddOpenApi();

// Registrar el servicio de contraseñas
builder.Services.AddScoped<ContrasenaService>();

// Registrar el servicio de tokens JWT
builder.Services.AddScoped<TokenService>();

// Registrar el inicializador de usuarios
builder.Services.AddScoped<InicializadorUsuarios>();

// Registrar el validador de tokens
builder.Services.AddScoped<ValidadorTokenService>();

// Registrar el servicio de auditoría de empleados
builder.Services.AddScoped<AuditoriaService>();

builder.Services.AddScoped<ReportePdfService>();

// Obtener la configuración de MySQL
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión.");

// Registrar el contexto de base de datos
builder.Services.AddDbContext<DiamondDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 4, 11))
    )
);

// ==========================================
// CONFIGURACIÓN DE AUTENTICACIÓN JWT
// ==========================================

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "No se encontró la clave secreta JWT.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "No se encontró el emisor JWT.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "No se encontró la audiencia JWT.");

// Convertir la clave Base64 a bytes
var keyBytes = Convert.FromBase64String(jwtKey);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "La clave JWT no tiene una longitud segura.");
}

// Registrar la autenticación JWT
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(keyBytes),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                ClockSkew = TimeSpan.Zero
            };

        // Validar el usuario y sus roles actuales
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var validador = context.HttpContext
                    .RequestServices
                    .GetRequiredService<ValidadorTokenService>();

                await validador.ValidarAsync(context);
            }
        };
    });


// ==========================================
// POLÍTICAS DE AUTORIZACIÓN
// ==========================================

builder.Services.AddAuthorization(options =>
{
    // Acceso exclusivo del administrador
    options.AddPolicy("SoloAdministrador", policy =>
        policy.RequireRole("Administrador"));

    // Acceso al módulo de pedidos
    options.AddPolicy("GestionPedidos", policy =>
        policy.RequireRole("Administrador", "Mesero"));

    // Acceso al módulo de cocina
    options.AddPolicy("GestionCocina", policy =>
        policy.RequireRole("Administrador", "Cocinero"));

    // Acceso al módulo de ventas
    options.AddPolicy("GestionVentas", policy =>
        policy.RequireRole("Administrador", "Cajero"));

    // Consulta de productos
    options.AddPolicy("ConsultarProductos", policy =>
        policy.RequireRole(
            "Administrador",
            "Mesero",
            "Cocinero",
            "Cajero"));

    // Consulta de pedidos
    options.AddPolicy("ConsultarPedidos", policy =>
        policy.RequireRole(
            "Administrador",
            "Mesero",
            "Cocinero",
            "Cajero"));
});


// ==========================================
// LIMITACIÓN DE INTENTOS DE INICIO DE SESIÓN
// ==========================================

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("LoginPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection
                .RemoteIpAddress?.ToString() ?? "desconocida",

            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                mensaje = "Demasiados intentos de inicio de sesión. Intenta nuevamente en un minuto."
            },
            cancellationToken: cancellationToken);
    };
});

var app = builder.Build();

// Configuración del entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Crear el administrador inicial
    using (var scope = app.Services.CreateScope())
    {
        var inicializador = scope.ServiceProvider
            .GetRequiredService<InicializadorUsuarios>();

        await inicializador.InicializarAsync();
    }
}

// Redireccionar las peticiones a HTTPS
app.UseHttpsRedirection();

// Habilitar el enrutamiento
app.UseRouting();

// Limitar solicitudes
app.UseRateLimiter();

// Verificar la identidad del usuario
app.UseAuthentication();

// Verificar los permisos del usuario
app.UseAuthorization();

// Habilitar los controladores
app.MapControllers();

// Iniciar la API
app.Run();
