using Demeter.Application.Services;
using Demeter.Infrastructure.Data;
using Demeter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Demeter.Domain.Interfaces;
using Demeter.Infrastructure.External;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DemeterDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IHortaRepository, HortaRepository>();
builder.Services.AddScoped<IHortaAppService, HortaService>();
builder.Services.AddScoped<ILeitorSensorExterno, LeitorSensorMock>();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

 