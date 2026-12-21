using Api;
using Infrastructure;
using Infrastructure.Mapping;
using Application;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets("7f93188f-fe30-4e6a-918d-8b64e84313a5");
}

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMediatR(config =>
    config.RegisterServicesFromAssembly(AssemblyReference.Assembly));
builder.Services.AddAutoMapper(config => { }, typeof(MappingProfile).Assembly);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
    options.AddPolicy("DevelopmentFrontend", policy => policy
        .WithOrigins("http://localhost:8081", "http://127.0.0.1:8081")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentFrontend");
    app.MapOpenApi();       
    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();