using QCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using QCore.QM.Database;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using TestingGrounds.DAL.Identity;
using Microsoft.Identity.Client;
using QCore.Infrastructure;
using QCore.QM.DAL.Implementation;
using EMS.API.Hubs;
using Serilog;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using QCore.Infrastructure.Filters;
using Microsoft.OpenApi;
using EMS.API.Hubs.IHubs;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using QCore.QM.Common.QM.Options;
using Microsoft.Extensions.Options;
using QCore.Infrastructure.ExceptionHandlers;
using static NodaTime.TimeZones.ZoneEqualityComparer;
using Scalar.AspNetCore;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;
using MySqlConnector;
using Microsoft.AspNetCore.OpenApi;
using Amazon.Runtime;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Writers;
using Swashbuckle.AspNetCore.SwaggerGen;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAuthorization(
    options =>
    {
        //Add claims policies here
        options.AddPolicy("Teller.view", policy =>
            policy.RequireClaim("Teller.View"));
    }
);
builder.Services.AddControllers();

builder.Services.AddOptions<MediaOptions>()
    .BindConfiguration("Media")
    .ValidateDataAnnotations()
    .ValidateOnStart();


// Logger Registration
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(services));

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
});

var qCoreConnectionString = await GetConnectionStringAsync(builder); 
builder.Services.QCoreServicesInit(qCoreConnectionString);

builder.Services
    .RemoveAll<IDbContextOptionsConfiguration<QCoreContext>>() //Needed to prevent weird error in EF Core 9
    .AddDbContext<QCoreContext>(options =>
{
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    options.UseMySql(qCoreConnectionString,
                        ServerVersion.AutoDetect(qCoreConnectionString));
    /*options.UseSqlServer(qCoreConnectionString,
                         x => x.UseNodaTime());*/
    options.EnableSensitiveDataLogging(true);
    options.EnableDetailedErrors(true);
});

IdentityOptions identityOptions = new();
{
    identityOptions.SignIn.RequireConfirmedEmail = false;
    //Temporarily set password requirements as weak for dev purposes, change for actual
    identityOptions.Password.RequiredLength = 6;
    identityOptions.User.RequireUniqueEmail = true;
    identityOptions.Password.RequireNonAlphanumeric = true;
    identityOptions.Password.RequireDigit = true;
    identityOptions.Password.RequireUppercase = true;
}
builder.Services
    .AddIdentityApiEndpoints<User>(opt => opt = identityOptions)
    .AddRoles<Role>()
    .AddUserStore<CustomUserStore>()
    .AddRoleStore<CustomRoleStore>()
    .AddDefaultTokenProviders();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


//Add support for Problem Details
builder.Services.AddProblemDetails(); 
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.ConfigureApplicationCookie(options =>
{
//    options.Cookie.Name = "QCoreAuthCookie";
//    options.Cookie.HttpOnly = true;
//    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; 
//    options.Cookie.SameSite = SameSiteMode.None; // allow diff port to get cookie
//    options.LoginPath = "/account/login";
//    options.SlidingExpiration = true;
      options.ExpireTimeSpan = TimeSpan.FromHours(12);
});


//For Scalar
builder.Services.AddOpenApi(
    options =>
    {
        options.AddSchemaTransformer((schema, context, cancellationToken) =>
            {
                if (context.JsonTypeInfo.Type == typeof(DateTime))
                {
                    schema.Example = OpenApiAnyFactory.CreateFromJson(JsonSerializer.Serialize(DateTime.Today));
                }
                return Task.CompletedTask;
        });
    }
); 

//builder.Services.AddTransient<IEmailSender, MailKitEmailSender>();

/*
builder.Services.Configure<MailKitEmailSenderOptions>(options =>
{
    options.Host_Address = "cloudmail105.zonecybersite.com";
    options.Host_Port = 465;
    options.Host_Username = "";
    options.Host_Password = "";
    options.Sender_EMail = "";
    options.Sender_Name = "My Sender Name";
});
*/


//Add JWT authentication
//!This is no longer needed due to use of Identity framework
/*
builder.Services.   (JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {

            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"])),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

        };
    });
*/

//For vite react frontend
var corsOrigins = builder.Configuration["WebUI_IP"]?.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(corsOrigins.ToArray())
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddRateLimiter(options =>
{
    // Configure a Fixed Window limiter
    options.AddFixedWindowLimiter("EKioskRequestViaQrLimiter", limiterOptions =>
    {
        limiterOptions.PermitLimit = 10;                     
        limiterOptions.Window = TimeSpan.FromSeconds(1);    
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;                      
    });

    // Configure a Fixed Window limiter
    options.AddFixedWindowLimiter("AppointmentOtpRequestLimiter", limiterOptions =>
    {
        limiterOptions.PermitLimit = 10;                     
        limiterOptions.Window = TimeSpan.FromSeconds(5);    
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;                      
    });

    // Custom response when the limit is exceeded
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync(
            "{\"error\": \"Rate limit exceeded. Try again later.\"}", token);
    };
});



builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"Input Bearer token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
      {
        {
          new OpenApiSecurityScheme
          {
            Reference = new OpenApiReference
              {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
              },
              Scheme = "jwt",
              Name = "Bearer",
              In = ParameterLocation.Header,
            },
            new List<string>()
          }
        });
});





var app = builder.Build();

var mediaOptions = app.Services.GetRequiredService<IOptions<MediaOptions>>().Value;

if (!Directory.Exists(mediaOptions.PhysicalPath))
{
    Directory.CreateDirectory(mediaOptions.PhysicalPath);
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Created media directory: {Path}", mediaOptions.PhysicalPath);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapSwagger().RequireAuthorization();

}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("AllowFrontend");
//app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(mediaOptions.PhysicalPath),
    RequestPath = mediaOptions.RequestPath,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    }
});

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler();

app.MapControllers();

app.MapHub<DisplayHub>("/displayHub");
app.MapHub<KioskHub>("/kioskHub");
app.MapHub<ETicketHub>("/eKioskHub");

app.MapCustomIdentityApi<User>();

app.Run();

static async Task<string> GetConnectionStringAsync(WebApplicationBuilder builder)
{
    bool forceUseConnectionString = builder.Configuration.GetValue<bool>("ForceUseAppsettingsConnectionString");

    if (forceUseConnectionString)
    {
        //Get Appsettings locally
        return builder.Configuration.GetConnectionString("QCore") ?? "No connection string found";
    }
    else
    {
        var useDevAccessKey = builder.Environment.IsDevelopment();

        return await GetConnectionStringFromSecretAsync(useDevAccessKey, builder.Environment, builder.Configuration);
    }
}

static async Task<string> GetConnectionStringFromSecretAsync(bool useDevAccessKey, IWebHostEnvironment env, ConfigurationManager configuration)
{
    var region = configuration.GetValue<String>("AWSSettings:Region");
    var rdsSecretName = configuration.GetValue<String>("AWSSettings:DbSecretName");


    IAmazonSecretsManager client;
    if (useDevAccessKey){
        var accessKeyId = configuration.GetValue<String>("AWSSettings:Dev:AccessKeyId");
        var secretAccessKey = configuration.GetValue<String>("AWSSettings:Dev:SecretAccessKey");

        AWSCredentials credentials = new BasicAWSCredentials(accessKeyId, secretAccessKey);
        client = new AmazonSecretsManagerClient(credentials, Amazon.RegionEndpoint.GetBySystemName(region));
    }
    else
    {
        //On running on prod assuming EC2, it should know the role attached to EC2 
        client = new AmazonSecretsManagerClient(Amazon.RegionEndpoint.GetBySystemName(region));
    }

    GetSecretValueRequest request = new GetSecretValueRequest
    {
        SecretId = rdsSecretName,
        VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
    };

    GetSecretValueResponse response;

    try
    {
        response = await client.GetSecretValueAsync(request);
    }
    catch (Exception e)
    {
        // For a list of the exceptions thrown, see
        // https://docs.aws.amazon.com/secretsmanager/latest/apireference/API_GetSecretValue.html
        throw;
    }

    var secret = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(response.SecretString)!;
    var connectionString = $"Uid={secret["username"].ToString()};Pwd={secret["password"].ToString()};Server={configuration.GetValue<String>("AWSSettings:DbServer")};Port={configuration.GetValue<uint>("AWSSettings:DbPort")};Database={configuration.GetValue<String>("AWSSettings:DbDatabase")};SslMode={ (configuration.GetValue<bool>("AWSSettings:DbSslModeRequired") ? "REQUIRED" : "DISABLED") };";

    if(configuration.GetSection("AWSSettings:DbKeepalive") != null)
    {
        connectionString += $"KeepAlive={configuration.GetValue<uint>("AWSSettings:DbKeepalive")};";
    }

    if(configuration.GetSection("AWSSettings:DbConnectionTimeout") != null)
    {
        connectionString += $"ConnectionTimeout={configuration.GetValue<uint>("AWSSettings:DbConnectionTimeout")};";
    }

    if(configuration.GetSection("AWSSettings:DbPooling") != null)
    {
        connectionString += $"Pooling={configuration.GetValue<bool>("AWSSettings:DbPooling")};";
    }

    return connectionString;
}
