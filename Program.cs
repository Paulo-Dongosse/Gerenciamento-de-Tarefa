using Microsoft.EntityFrameworkCore;
using Siatema_DeGerenciamentoDe_Tarefa.Context;
using System.Text.Json.Serialization; // 👈 precisa importar para usar JsonStringEnumConverter

var builder = WebApplication.CreateBuilder(args);

// Adiciona o contexto do banco MySQL
builder.Services.AddDbContext<OrganizadorContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("mysql"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("mysql"))
    );
});

// Ativa suporte a Controllers e converte enums para texto no JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 👇 Isso faz o JSON mostrar "Pendente" / "Finalizado" em vez de 0 / 1
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Ativa Swagger (documentação da API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativa Swagger no modo de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapeia todos os Controllers
app.MapControllers();

app.Run();
