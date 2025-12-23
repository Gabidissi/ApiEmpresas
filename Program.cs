using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ApiEmpresas.Data;
using ApiEmpresas.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ApiEmpresas",
        Version = "v1"
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=empresas.db")
);


builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();

var app = builder.Build();

app.UseDeveloperExceptionPage(); 

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiEmpresas v1");
});

app.UseAuthorization();
app.MapControllers();
app.Run();
