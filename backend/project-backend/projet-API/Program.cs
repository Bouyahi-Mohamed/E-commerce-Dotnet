using Microsoft.EntityFrameworkCore;
using project_context;

var builder = WebApplication.CreateBuilder(args);
var Cnx = builder.Configuration.
    GetConnectionString("ConnectionString");
builder.Services.AddDbContext<DataContext>(options =>
                     options.UseSqlServer
                     (Cnx, b => b.MigrationsAssembly("projet-API")));


// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<DataContext>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Projet DOTNET" });
});
var app = builder.Build();


// Configure the HTTP request pipeline.
app.UseAuthorization();
app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V2");
});

app.Run();
