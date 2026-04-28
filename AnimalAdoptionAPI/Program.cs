using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Servicios ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "🐾 API de Adopción y Rescate Animal",
        Version = "v1",
        Description = """
            Sistema de gestión para el rescate y adopción de animales.
            Permite listar, registrar y administrar mascotas disponibles para adopción.
            
            **Proyecto:** Diplomado DevOps & Cloud Computing
            **Práctica 1:** CI/CD con GitHub Actions
            """,
        Contact = new OpenApiContact
        {
            Name = "Equipo DevOps",
            Email = "devops@adopcionanimal.cl"
        }
    });

    // Incluir comentarios XML en Swagger
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// ─── Aplicación ──────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "API Adopción Animal v1");
    options.RoutePrefix = string.Empty; // Swagger en la raíz
    options.DocumentTitle = "API de Adopción Animal";
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Endpoint de salud (health check)
app.MapGet("/health", () => Results.Ok(new
{
    estado = "OK",
    timestamp = DateTime.UtcNow,
    version = "1.0.0",
    servicio = "API Adopción Animal"
})).WithTags("Health");

app.Run();
