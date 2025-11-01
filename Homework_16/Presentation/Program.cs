using Core.Interfaces;
using FluentValidation;
using Infrastructure.Repos;
using Infrastructure.Services;
using Infrastructure.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IPersonRepo, PersonRepo>();
builder.Services.AddScoped<IPersonMapper, PersonMapper>();

builder.Services.AddValidatorsFromAssemblyContaining<PersonUpdateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<PersonCreateValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
