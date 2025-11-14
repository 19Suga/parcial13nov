using Microsoft.EntityFrameworkCore;
using nov13parcial.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<InventarioContext>(options =>
    options.UseInMemoryDatabase("InventarioDb"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
