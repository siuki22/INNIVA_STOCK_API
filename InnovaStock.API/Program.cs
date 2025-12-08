

using InnovaStock.API.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

string base64 = builder.Configuration.GetConnectionString("DefaultConnection");
string conexionDecodificada = string.Empty;

try
{
    byte[] bytes = Convert.FromBase64String(base64);
    conexionDecodificada = Encoding.UTF8.GetString(bytes);
}
catch (Exception ex)
{
    Console.WriteLine("Error al decodificar Base64:");
    Console.WriteLine(ex.Message);
}
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(7032, listenOptions => listenOptions.UseHttps());
    serverOptions.ListenAnyIP(5286);
});

builder.Services.AddDbContext<InnovaStockDbContext>(options =>
    options.UseNpgsql(conexionDecodificada));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAllOrigins");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
