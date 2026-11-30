using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Middleware;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = contexto =>
    {
        var mensaje = string.Join(
            " ",
            contexto.ModelState
                .Where(entrada => entrada.Value?.Errors.Count > 0)
                .SelectMany(entrada => entrada.Value!.Errors)
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "Dato inválido"
                    : error.ErrorMessage));

        return new BadRequestObjectResult(new { mensaje });
    };
});

//JSON
builder.Services.AddScoped<IUsuarioRepository, UsuarioJSONRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaJSONRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoJSONRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionJSONRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoJSONRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoJSONRepository>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

var app = builder.Build();

app.UseMiddleware<ManejadorErroresMiddleware>();
app.UseStatusCodePages(async contexto =>
{
    contexto.HttpContext.Response.ContentType = "application/json";
    await contexto.HttpContext.Response.WriteAsJsonAsync(new
    {
        mensaje = contexto.HttpContext.Response.StatusCode == StatusCodes.Status404NotFound
            ? "La ruta solicitada no existe"
            : "La solicitud no pudo completarse"
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //Mapear el Swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API de E-Commerce V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();