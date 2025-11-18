using Aspose.Pdf.Operators;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using PlasticHouseWebAPI;
using PlasticHouseWebAPI.Aplication.Services;
using PlasticHouseWebAPI.Application.Services;
using PlasticHouseWebAPI.HealthChecks;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using Serilog;
using System.Text;
using WebAPI.DATAS;
using WebAPI.DATAS.Configuration;
using WebAPI.DATAS.Repository;
using WebAPI.DATAS.Security;
using WebAPI.MODEL.Configuration;
using WebAPI.MODEL.Security;
using DataRepo = WebAPI.DATAS.Repository;
using PlasticHouseWebAPI.Application.Middleware;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        //INYECCION DE LOS REPOSITORIOS 
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString")));

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, CustomClaimsPrincipalFactory>();

        //prueba de codigo
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Corspolicy",
                builder =>
                {
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
        });


        //Configuración de tipos roles de la aplicación
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Empleado", policy => policy.RequireRole("Empleado"));
            options.AddPolicy("Administrador", policy => policy.RequireRole("Administrador"));
        });



        //Configuración de la integración y validación de Autorización
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WebAPI",
                Version = "v1"
            });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = $@"JWT Authorization header using the Bearer scheme. +
                                \r\n\r\n Enter prefix (Bearer), space, and then your token.
                                Example: 'Bearer 1a234ert789fgcv%4578...'"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });

        //Inyectando el modelo JwtConfig y le estamos cargando el objeto JwtConfig del archivo appsettings.json
        builder.Services.Configure<JwtConfig>(builder.Configuration.GetSection("JwtConfig"));
        var secret = builder.Configuration.GetSection("JwtConfig:Secret").Value;


        // 1️⃣ Configurar MongoDB
        builder.Services.AddSingleton<IMongoDatabase>(sp =>
        {
            var mongoSection = builder.Configuration.GetSection("MongoDbSettings");

            var connectionString = mongoSection["MongoDb"];
            var databaseName = mongoSection["DatabaseName"];

            if (string.IsNullOrEmpty(connectionString))
                throw new Exception("MongoDbSettings:MongoDb is NULL");

            if (string.IsNullOrEmpty(databaseName))
                throw new Exception("MongoDbSettings:DatabaseName is NULL");

            var client = new MongoClient(connectionString);
            return client.GetDatabase(databaseName);
        });


        builder.Services.AddSingleton<IMemoryMetricsRepository, MemoryMetricsRepository>();

        //ping
        // Repositorio 
        builder.Services.AddSingleton<IPingMetricsRepository, PingMetricsRepository>();
        // Servicio 


        //request metric 
        builder.Services.AddSingleton<IRequestMetricsRepository, RequestMetricsRepository>();

        //response time
        builder.Services.AddSingleton<ITiempoRespuestaRepository, TiempoRespuestaRepository>();

        //fail try
        builder.Services.AddSingleton<IIntentosFallidosRepository, IntentosFallidosRepository>();

        //token use
        builder.Services.AddSingleton<ITokenUsoRepository, TokenUsoRepository>();



        builder.Services.Configure<PingMetricsSettings>(
            builder.Configuration.GetSection("PingMetrics"));
        builder.Services.AddHostedService<PingMetricsService>();


        builder.Services.Configure<MemoryMetricsSettings>(
        builder.Configuration.GetSection("MemoryMetrics"));
        builder.Services.AddHostedService<MemoryMetricsService>();
        builder.Services.AddHealthChecks()
        .AddCheck<MemoryHealthCheck>("memory_check");

        builder.Services.AddScoped<UserRepository>();
        builder.Services.AddScoped<RolesRepository>();
        builder.Services.AddScoped<PurchaseRepository>();
        builder.Services.AddScoped<SalesRepository>();
        builder.Services.AddControllers();



        //AddAuthentication permite agregar y personalizar los permisos que se requieren para autenticar
        builder.Services.AddAuthentication(options =>
        {
            //Definir los esquemas de autenticacion estandar/por defecto de la API
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }
        )
            //Agregar las opciones del Jwt
            .AddJwtBearer(jwt =>
            {
                var key = Encoding.ASCII.GetBytes(secret);

                //Indica que el token debe guardarse una vez que la autenticacion fue verdadera
                jwt.SaveToken = true;

                //Configuracion de parametros de validacion del token
                jwt.TokenValidationParameters = new TokenValidationParameters()
                {
                    //Asegurar que la key del token siempre sea validada
                    ValidateIssuerSigningKey = true,

                    //Validacion de que la key que se recibe es igual a la key creada o generada
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    //Asegurar que no hubo manipulacion del token desde que lo emitio su emisor
                    ValidateIssuer = false,

                    //Validar el destinatario para el cual el token fue creado
                    ValidateAudience = false,

                    //Valida el tiempo de vida del token
                    ValidateLifetime = true,

                    //Tiempo de expiracion del token
                    RequireExpirationTime = true
                };
            }
          );

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFlutterWeb",
                policy => policy
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
        });


        var app = builder.Build();



        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRouting();
        app.UseCors("Corspolicy");
        //app.UseHttpsRedirection();

        app.UseCors("AllowFlutterWeb");

        app.UseAuthentication();

        app.UseAuthorization();

        //metrics

        app.UseMiddleware<RequestMetricsMiddleware>();
        app.UseMiddleware<TiempoRespuestaMiddleware>();
        app.UseMiddleware<IntentosFallidosMiddleware>();
        app.UseMiddleware<TokenUsoMiddleware>();

        app.MapControllers();

        app.Run();

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
        app.MapHealthChecks("/health/memory", new HealthCheckOptions
        {
            Predicate = (check) => check.Name == "memory_check"
        });

        WebApplication.CreateBuilder(args);

        //CONFIGURACIÓN E INTEGRACIÓN DE SERILOG (Código Inalcanzable)
        Log.Logger = new LoggerConfiguration()
            // ... tus configuraciones de Serilog ...
            .CreateLogger();
        builder.Host.UseSerilog();
        WebApplication webApplication = builder.Build();
        var application = webApplication;
        try
        {

            var application1 = builder.Build();

            // ...

            app.UseAuthorization();
            app.MapControllers();
            app.UseHttpsRedirection();
            app.MapControllers();
            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            // ... tu configuración de SQL Server
            options.AddInterceptors(new QueryTimeInterceptor(
                builder.Services.BuildServiceProvider().GetRequiredService<ILogger<QueryTimeInterceptor>>()
            ));
        });
        builder.Services.AddTransient<QueryTimeInterceptor>();

        // Agrega el Health Check service
        builder.Services.AddHealthChecks()
            // Verifica la conexión a la BD a través de EF Core
            .AddDbContextCheck<ApplicationDbContext>();

        // Mapea el Health Check endpoint
        app.MapHealthChecks("/health");
        // Opcional: Para obtener detalles de la BD
        app.MapHealthChecks("/health/db", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
        // 1. Registrar el filtro como un servicio
        builder.Services.AddScoped<ValidationFilter>();

        // 2. Aplicar el filtro a todos los controladores
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add(typeof(ValidationFilter));
            // Ya puedes registrar aquí el GlobalExceptionFilter si aún no lo hiciste
        });
    }
}