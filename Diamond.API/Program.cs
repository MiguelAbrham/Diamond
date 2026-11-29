
using Diamond.API.Data;
using Diamond.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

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
    });

// Registrar la autorización
builder.Services.AddAuthorization();

var app = builder.Build();

// Configuración del entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Crear el administrador inicial
    // únicamente en el entorno de desarrollo
    using (var scope = app.Services.CreateScope())
    {
        var inicializador = scope.ServiceProvider
            .GetRequiredService<InicializadorUsuarios>();

        await inicializador.InicializarAsync();
    }
}

// Redireccionar las peticiones a HTTPS
app.UseHttpsRedirection();

// Verificar la identidad del usuario
app.UseAuthentication();

// Verificar los permisos del usuario
app.UseAuthorization();

// Habilitar los controladores
app.MapControllers();

// Iniciar la API
app.Run();
