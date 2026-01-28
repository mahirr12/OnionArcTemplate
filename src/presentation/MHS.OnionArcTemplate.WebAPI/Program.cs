using MHS.OnionArcTemplate.Application.Extentions;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Persistence.Data;
using MHS.OnionArcTemplate.Persistence.Extentions;
using MHS.OnionArcTemplate.WebAPI.Extentions;
using Microsoft.AspNetCore.Identity;
using MHS.OnionArcTemplate.Contracts.Settings;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbRegister(builder.Configuration); // this method is defined in your Persistence
builder.Services.AddJWTRegister(builder.Configuration);
builder.Services.AddRepositoryRegister();
builder.Services.AddApplicationService(); //  this method is defined in your Application project
builder.Services.AddExceptionService(); // this method is defined in your WebAPI project
builder.Logging.AddCustomSerilog(); // this method is defined in your WebAPI project

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JWT"));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();

app.Run();
