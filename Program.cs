var builder = WebApplication.CreateBuilder(args);

// Servicios para controladores
builder.Services.AddControllers();

// Swagger (útil para pruebas en desarrollo)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Autenticación y autorización (lo añadiremos luego con JWT)
app.UseAuthorization();

app.MapControllers();

app.Run();