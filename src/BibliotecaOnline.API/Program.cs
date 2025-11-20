using BibliotecaOnline.API.Configurations;
using BibliotecaOnline.API.Validators;
using BibliotecaOnline.Application.DTOs;
using BibliotecaOnline.Domain.Interfaces;
using BibliotecaOnline.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração de ambientes
var configuration = builder.Configuration;

// Configuração do banco de dados
var connectionString = configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configuração de serviços
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Biblioteca Online API",
        Version = "v1",
        Description = "API para gerenciamento de biblioteca com gêneros, autores e livros",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Biblioteca Online",
            Email = "contato@bibliotecaonline.com"
        }
    });

    // Configuração para XML comments (opcional)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Configuração de validadores
builder.Services.AddScoped<IValidator<GeneroCreateDto>, GeneroCreateDtoValidator>();
builder.Services.AddScoped<IValidator<GeneroUpdateDto>, GeneroUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<AutorCreateDto>, AutorCreateDtoValidator>();
builder.Services.AddScoped<IValidator<AutorUpdateDto>, AutorUpdateDtoValidator>();
builder.Services.AddScoped<IValidator<LivroCreateDto>, LivroCreateDtoValidator>();
builder.Services.AddScoped<IValidator<LivroUpdateDto>, LivroUpdateDtoValidator>();

// Configuração de AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// Configuração de injeção de dependência
builder.Services.AddDependencyInjection();

// Configuração de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configuração do pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca Online API v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Aplicação de migrações automaticamente (em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<BibliotecaContext>();
        dbContext.Database.Migrate();
    }
}

app.Run();