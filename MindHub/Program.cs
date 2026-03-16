using MindHub.Repositories;
using MindHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<HabitRepository>();
builder.Services.AddSingleton<MetaRepository>();
builder.Services.AddSingleton<HabitService>();
builder.Services.AddSingleton<MetaService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
