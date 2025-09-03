using Microsoft.EntityFrameworkCore;
using TodoApi_BDD.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContextFactory<TodoDbContext>((_, options) =>
{
    options.UseSqlServer(
        "Data Source=localhost;Database=Todo;Integrated Security=true;TrustServerCertificate=True");
});
builder.Services.AddTransient<ITodoRepository, TodoRepository>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseHttpsRedirection();
app.Run();