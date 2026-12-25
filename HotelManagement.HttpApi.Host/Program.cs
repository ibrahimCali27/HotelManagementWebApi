using FluentValidation;
using HotelManagement.Application.AppService;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Application.Contracts.Validators;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using HotelManagement.EntityFrameworkCore.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using System.Text;
var allowedFunctions = new HashSet<(string Service, string Method)>
{
    (nameof(ReservationAppService), nameof(ReservationAppService.CreateAsync)),
    (nameof(TransactionRepository), nameof(TransactionRepository.AddTransaction)),
    (nameof(ReservationAppService), nameof(ReservationAppService.DeleteAsync)),
    (nameof(ReservationAppService), nameof(ReservationAppService.UpdateAsync)),
    (nameof(TransactionRepository), nameof(TransactionRepository.DepositTransaction))
};

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()

    // Tüm loglar
    .WriteTo.Console()
    .WriteTo.File(
        "logs/log-.txt",
        rollingInterval: RollingInterval.Day)

    // Sadece önemli işlemler
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(le =>
            le.Properties.TryGetValue("Service", out var svcProp) &&
            le.Properties.TryGetValue("Method", out var methodProp) &&
            svcProp is ScalarValue { Value: string service } &&
            methodProp is ScalarValue { Value: string method } &&
            allowedFunctions.Contains((service, method)))
        .WriteTo.File(
            "ImportantLogs/log-.txt",
            rollingInterval: RollingInterval.Day))

    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection bulunamadı!");

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Host.UseSerilog();
builder.Services
    .AddOptions<BookingRules>()
    .Bind(builder.Configuration.GetSection(BookingRules.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILogger<Program>>();

        foreach (var state in context.ModelState)
        {
            foreach (var error in state.Value.Errors)
            {
                logger.LogWarning(
                    "Validation failed. Field: {Field}, Error: {Error}",
                    state.Key,
                    error.ErrorMessage);
            }
        }

        return new BadRequestObjectResult(context.ModelState);
    };
});
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();

            logger.LogWarning(
                "Unauthorized access attempt. Path: {Path}",
                context.Request.Path);
            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Geçersiz veya eksik token."
            });
        },

        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();

            logger.LogWarning(
                "Forbidden access attempt. Path: {Path}",
                context.Request.Path);
            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Bu işlemi yapma yetkiniz yok."
            });
        }
    };
});

builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IHotelAppService, HotelAppService>();
builder.Services.AddScoped<IRoomAppService, RoomAppService>();
builder.Services.AddScoped<IReservationAppService, ReservationAppService>();
builder.Services.AddScoped<UserValidationService>();
builder.Services.AddScoped<IJWTAppService, JWTAppService>();
builder.Services.AddScoped<ICommentAppService, CommentAppService>();
builder.Services.AddScoped<IBackgroundAppService, BackgroundAppService>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ReservationAppService>();
builder.Services.AddScoped<CommentAppService>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IReservationRepository,ReservationRepository>();
builder.Services.AddScoped<BackgroundRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<TransactionRepository>();
builder.Services.AddScoped<HotelRepository>();
builder.Services.AddScoped<CommentRepository>();
builder.Services.AddScoped<BackgroundAppService>();
// In Application DI registration (e.g., AddApplication):
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingProfile).Assembly
);
builder.Services.AddValidatorsFromAssemblyContaining<CreateReservationValidator>();

builder.Services.AddSingleton<IErrorMessageProvider, JsonErrorMessageProvider>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped<HotelDomainService>();
builder.Services.AddScoped<UserDomainService>();
builder.Services.AddScoped<RoomDomainService>();
builder.Services.AddScoped<ReservationDomainService>();
builder.Services.AddScoped<TransactionDomainService>();
builder.Services.AddScoped<CommentDomainService>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "HotelManagement", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the access token only. Swagger UI adds the 'Bearer ' prefix."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Store API v1");
        options.EnablePersistAuthorization();
    });
}
;

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
