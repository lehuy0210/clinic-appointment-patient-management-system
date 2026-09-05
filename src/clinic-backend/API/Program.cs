using BullMQ;
using Data;
using Dtos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Repositories;
using Repositories.Appointments;
using Repositories.AvailableSlot;
using Repositories.Dashboard;
using Repositories.Doctor;
using Repositories.Examinations;
using Repositories.Medicines;
using Repositories.Prescriptions;
using Repositories.SystemLog;
using Services;
using Services.Appointments;
using Services.AvailableSlot;
using Services.Dashboard;
using Services.Doctor;
using Services.Examinations;
using Services.Medicines;
using Services.Prescriptions;
using Services.SystemLog;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var redisConnectionString = builder.Configuration.GetConnectionString("Redis") ?? throw new InvalidOperationException("Chuỗi kết nối Redis không tìm thấy."); ;
var redisConnection = ConnectionMultiplexer.Connect(redisConnectionString);
builder.Services.AddSingleton<IConnectionMultiplexer>(redisConnection);

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthenticationRepository>();
builder.Services.AddScoped<AuthenticationService>();
builder.Services.AddScoped<PatientRecordRepository>();
builder.Services.AddScoped<PatientRecordService>();
builder.Services.AddScoped<AccountManagementRepository>();
builder.Services.AddScoped<AccountManagementService>();
builder.Services.AddScoped<WorkScheduleRepository>();
builder.Services.AddScoped<WorkScheduleService>();
builder.Services.AddScoped<BookingAppointmentService>();
builder.Services.AddScoped<CancelAppointmentService>();
builder.Services.AddScoped<CancelAppointmentRepository>();
builder.Services.AddScoped<UpdateAppointmentRepository>();
builder.Services.AddScoped<UpdateAppointmentService>();
builder.Services.AddScoped<ConfirmAppointmentRepository>();
builder.Services.AddScoped<ConfirmAppointmentService>();
builder.Services.AddScoped<CreateExaminationFormRepository>();
builder.Services.AddScoped<CreateExaminationFormService>();
builder.Services.AddScoped<GetPatientAppointmentRepository>();
builder.Services.AddScoped<GetPatientAppointmentService>();
builder.Services.AddScoped<CreatePrescriptionRepository>();
builder.Services.AddScoped<CreatePrescriptionService>();
builder.Services.AddScoped<GetExaminationFormRepository>();
builder.Services.AddScoped<GetExaminationFormService>();
builder.Services.AddScoped<AvailableSlotRepository>();
builder.Services.AddScoped<AvailableSlotService>();
builder.Services.AddScoped<GetDoctorRepository>();
builder.Services.AddScoped<GetDoctorService>();
builder.Services.AddScoped<GetSpecialtyRepository>();
builder.Services.AddScoped<GetSpecialtyService>();
builder.Services.AddScoped<GetMonthlyScheduleRepository>();
builder.Services.AddScoped<GetMonthlyScheduleService>();
builder.Services.AddScoped<GetMedicineListRepository>();
builder.Services.AddScoped<GetMedicineListService>();
builder.Services.AddScoped<GetSystemLogRepository>();
builder.Services.AddScoped<GetSystemLogService>();
builder.Services.AddScoped<GetDashboardRepository>();
builder.Services.AddScoped<GetDashboardService>();

builder.Services.AddHttpClient();

// Add services to the container.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true; 
    });

System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"] ?? throw new InvalidOperationException("Key bí mật của JWT không tìm thấy.");
var key = Encoding.UTF8.GetBytes(jwtKey);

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
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        RoleClaimType = ClaimTypes.Role
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Cookies["access_token"];
            if (string.IsNullOrEmpty(token))
            {
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = authHeader.Substring("Bearer ".Length).Trim();
                }
            }

            if (!string.IsNullOrEmpty(token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        },

        OnAuthenticationFailed = context =>
        {
            if (context.Request.Cookies.ContainsKey("access_token"))
            {
                context.Response.Cookies.Delete("access_token", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    SameSite = SameSiteMode.Lax
                });
            }

            context.NoResult();
            return Task.CompletedTask;
        },

        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var result = System.Text.Json.JsonSerializer.Serialize(new { message = "Unauthorized: Bạn chưa đăng nhập hoặc token không hợp lệ." });
            return context.Response.WriteAsync(result);
        },

        OnForbidden = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            var result = System.Text.Json.JsonSerializer.Serialize(new { message = "Forbidden: Bạn không có quyền để truy cập chức năng này." });
            return context.Response.WriteAsync(result);
        }
    };

});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Clinic API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập 'Bearer' [khoảng trắng] và token của bạn. Ví dụ: 'Bearer [token]'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] { }
        }
    });
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteFrontend", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
               .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseSession();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowViteFrontend");

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<API.Middlewares.GlobalExceptionMiddleware>();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ClinicDbContext>();

        var connectionString = context.Database.GetConnectionString();
        var sqlBuilder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
        var dbName = string.IsNullOrEmpty(sqlBuilder.InitialCatalog) ? "ClinicSystem" : sqlBuilder.InitialCatalog;
        sqlBuilder.InitialCatalog = "master";

        using (var masterConnection = new Microsoft.Data.SqlClient.SqlConnection(sqlBuilder.ConnectionString))
        {
            masterConnection.Open();
            using (var command = masterConnection.CreateCommand())
            {
                command.CommandText = $"IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{dbName}') CREATE DATABASE [{dbName}];";
                command.ExecuteNonQuery();
            }
        }

        context.Database.Migrate();
    }
    catch(Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Đã xảy ra lỗi khi tự động khởi tạo Database.");
    }
}

app.Run();
