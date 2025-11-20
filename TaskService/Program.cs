using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Application.Mappers;
using Application.UseCases;
using Infrastructrure.Command;
using Infrastructrure.HttpRequests;
using Infrastructrure.Persistence;
using Infrastructrure.Query;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Refit;
using System.Text;
using System.Text.Json.Serialization;
using TaskService.Services;
using Template.Http;
using Template.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add dependencies to the container.
builder.Services.AddScoped<IEventTaskCommand, EventTaskCommand>();
builder.Services.AddScoped<IEventTaskQuery, EventTaskQuery>();
builder.Services.AddScoped<IEventTaskService, EventTaskService>();
builder.Services.AddScoped<IEventTaskMapper, EventTaskMapper>();

// Blueprints
builder.Services.AddScoped<IBlueprintService, BlueprintService>();
builder.Services.AddScoped<IBlueprintQuery, BlueprintQuery>();
builder.Services.AddScoped<IBlueprintCommand, BlueprintCommand>();
builder.Services.AddScoped<IBlueprintMapper, BlueprintMapper>();

// Mappers
builder.Services.AddScoped<IEventTaskMapper, EventTaskMapper>();

#region -------------------- Refit Task Client Configuration --------------------
builder.Services.AddRefitClient<IEventApi>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri(builder.Configuration["Services:EventUrl"] ?? "https://localhost:7001");
    })
    .AddHttpMessageHandler<AuthHeaderHandler>();
builder.Services.AddScoped<IEventRequest, EventRequest>();

builder.Services.AddRefitClient<IServiceApi>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri(builder.Configuration["Services:ServiceUrl"] ?? "https://localhost:7002");
    })
    .AddHttpMessageHandler<AuthHeaderHandler>();
builder.Services.AddScoped<IServiceRequest, ServiceRequest>();

// Handler para propagar Authorization
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AuthHeaderHandler>();
#endregion

#region -------------------- CORS --------------------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins(
                              "http://localhost:5500",
                              "http://127.0.0.1:5501",
                              "http://127.0.0.1:5500",
                              "http://127.0.0.1:3000",
                              "https://tu-frontend-produccion.vercel.app"
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                      });
});
#endregion

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers() // Adding Enum convertion
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Para que Swagger entienda DateOnly como un string con formato date
builder.Services.AddSwaggerGen(options =>
{
    options.MapType<DateOnly>(() => new OpenApiSchema
    {
        Type = "string",
        Format = "date",
        Example = new OpenApiString(DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd"))
    });
});


var connectionString = builder.Configuration["ConnectionString"];
builder.Services.AddDbContext<TaskDbContext>(options => options.UseSqlServer(connectionString));

#region -------------------- JWT Placeholder --------------------  
var jwtSecretKey = builder.Configuration["JwtSettings:SecretKey"];
var key = Encoding.UTF8.GetBytes(jwtSecretKey);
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
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
#endregion

builder.Services.AddScoped<IJwtService, JwtService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors(MyAllowSpecificOrigins);

// -------------------- JWT Placeholder --------------------
app.UseAuthentication();

app.UseAuthorization();

// Manejo global de excepciones
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    db.Database.Migrate();
}

app.Run();