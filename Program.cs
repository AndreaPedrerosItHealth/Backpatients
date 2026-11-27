using ApiPaciente.Interfaces;
using ApiPaciente.Models;
using ApiPaciente.Repositore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Cuando el modelo no es válido (validaciones de PatientModel o JSON mal formado),
        // se responde con el mismo formato Reply que usa el resto de la API
        options.InvalidModelStateResponseFactory = context =>
        {
            var parametros = context.ActionDescriptor.Parameters.Select(p => p.Name).ToHashSet();
            var errores = new List<string>();

            foreach (var (campo, estado) in context.ModelState)
            {
                if (estado.Errors.Count == 0) continue;

                if (campo.StartsWith("$"))
                {
                    // Error al leer el JSON, por ejemplo "fechaNacimiento": "abc"
                    var nombre = campo.TrimStart('$', '.');
                    errores.Add(string.IsNullOrEmpty(nombre)
                        ? "El cuerpo de la petición no es un JSON válido."
                        : $"El campo {nombre} tiene un formato inválido.");
                }
                else if (campo.Length > 0 && !parametros.Contains(campo))
                {
                    // Validaciones de PatientModel (ya traen el mensaje en español)
                    errores.AddRange(estado.Errors.Select(e => e.ErrorMessage));
                }
            }

            if (errores.Count == 0)
            {
                errores.Add("Debe enviar los datos del paciente.");
            }

            return new BadRequestObjectResult(new Reply
            {
                Flag = false,
                Message = "El paciente tiene datos inválidos",
                Data = errores
            });
        };
    });

// Singleton: la lista de pacientes vive en memoria y debe mantenerse entre peticiones
builder.Services.AddSingleton<IPatient, PatiensRepository>();

// CORS: permite que el front de Angular (localhost:4200) consuma la API
const string CorsAngular = "CorsAngular";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsAngular, policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors(CorsAngular);

app.UseAuthorization();

app.MapControllers();

app.Run();
