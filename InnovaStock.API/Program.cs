/*using InnovaStock.API.Contexts;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Configurar Kestrel con TUS puertos
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(7032, listenOptions => listenOptions.UseHttps()); 
    serverOptions.ListenAnyIP(5286); 
});

builder.Services.AddDbContext<InnovaStockDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAllOrigins");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();*/
/*

using InnovaStock.API.Contexts;
using InnovaStock.API.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Obtener la cadena ENCRIPTADA desde appsettings.json
var encryptedConn = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Desencriptar la cadena
var decryptor = new EncriptacionService();
var realConnection = decryptor.Decrypt(encryptedConn);

// 3. Configurar DbContext con la cadena desencriptada
builder.Services.AddDbContext<InnovaStockDbContext>(options =>
    options.UseNpgsql(realConnection));

// Configurar Kestrel con tus puertos
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(7032, listenOptions => listenOptions.UseHttps());
    serverOptions.ListenAnyIP(5286);
});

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
*/

using InnovaStock.API.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ------------------
// Decodificar la cadena Base64 desde appsettings.json
// ------------------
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

// Configurar Kestrel con tus puertos
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(7032, listenOptions => listenOptions.UseHttps());
    serverOptions.ListenAnyIP(5286);
});

// Configurar DbContext con la cadena decodificada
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
