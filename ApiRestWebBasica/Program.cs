using ApiRestWebBasica.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios de la API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ProductoService>();

var app = builder.Build();

// Swagger habilitado para ver y probar los endpoints
app.UseSwagger();
app.UseSwaggerUI();

// Archivos web: wwwroot/index.html, app.js y styles.css
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// Si entran a una ruta no encontrada desde el navegador, carga la web principal
app.MapFallbackToFile("index.html");

app.Run();
