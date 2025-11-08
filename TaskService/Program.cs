using Application.Interfaces;
using Application.Interfaces.IMappers;
using Application.Mappers;
using Application.Services;
using Application.UseCases;
using Infrastructrure.Command;
using Infrastructrure.Persistence;
using Infrastructrure.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Template.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IGenericoMapper, GenericoMapper>();

builder.Services.AddScoped<IGeneroCommand, GeneroCommand>();
builder.Services.AddScoped<IGeneroQuery, GeneroQuery>();
builder.Services.AddScoped<IGeneroService, GeneroService>();

builder.Services.AddScoped<IArtistaCommand, ArtistaCommand>();
builder.Services.AddScoped<IArtistaQuery, ArtistaQuery>();
builder.Services.AddScoped<IArtistaService, ArtistaService>();

builder.Services.AddScoped<IAlbumCommand, AlbumCommand>();
builder.Services.AddScoped<IAlbumQuery, AlbumQuery>();
builder.Services.AddScoped<IAlbumService, AlbumService>();
builder.Services.AddScoped<IAlbumMapper, AlbumMapper>();

builder.Services.AddScoped<IEventTaskMapper, EventTaskMapper>();

builder.Services.AddScoped<IEventTaskCommand, EventTaskCommand>();
builder.Services.AddScoped<IEventTaskQuery, EventTaskQuery>();
builder.Services.AddScoped<IEventTaskService, EventTaskService>();

// -------------------- CORS --------------------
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

builder.Services.AddControllers();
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



var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TaskDbContext>(options => options.UseSqlServer(connectionString));

// -------------------- JWT Placeholder --------------------
// Cuando tengamos el microservicio de usuarios, descomentar y configurar JWT
// var jwtSecretKey = builder.Configuration["Jwt:secretKey"];
// var key = Encoding.UTF8.GetBytes(jwtSecretKey);
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.RequireHttpsMetadata = true;
//     options.SaveToken = true;
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuerSigningKey = true,
//         IssuerSigningKey = new SymmetricSecurityKey(key),
//         ValidateIssuer = false,
//         ValidateAudience = false,
//         ValidateLifetime = true,
//         ClockSkew = TimeSpan.Zero
//     };
// });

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
// app.UseAuthentication();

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