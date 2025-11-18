
// using futbol_api.Services;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.OpenApi;


// var builder = WebApplication.CreateBuilder(args);

// // Controllers + JSON
// builder.Services.AddControllers()
//     .AddNewtonsoftJson();

// // Services personalizados
// builder.Services.AddScoped<TeamService>();
// builder.Services.AddScoped<PlayerService>();
// builder.Services.AddScoped<MatchService>();

// // PostgreSQL
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
// );

// // AutoMapper
// builder.Services.AddAutoMapper(typeof(Program));

// //CORS
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAngular", builder =>
//     {
//         builder.AllowAnyOrigin()
//                .AllowAnyMethod()
//                .AllowAnyHeader();
//     });
// });

// // Swagger
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Futbol API",
//         Version = "v1"
//     });
// });

// var app = builder.Build();

// // Swagger UI
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// app.MapControllers();
// app.Run();
using futbol_api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON
builder.Services.AddControllers()
    .AddNewtonsoftJson();

// Services personalizados
builder.Services.AddScoped<TeamService>();
builder.Services.AddScoped<PlayerService>();
builder.Services.AddScoped<MatchService>();

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// CORS - Configuración más específica (usa esta)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL de Angular
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Futbol API",
        Version = "v1"
    });
});

var app = builder.Build();

// 🔥 IMPORTANTE: Añade el middleware CORS ANTES de MapControllers
app.UseCors("AllowAngular"); // 👈 ESTA LÍNEA FALTABA

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting(); // 👈 Añade esto también si no lo tienes

app.MapControllers();

app.Run();