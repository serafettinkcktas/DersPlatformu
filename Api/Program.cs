using Infrastructure;
using Infrastructure.Mapping;
using Application;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
if (builder.Environment.IsDevelopment())
{
        builder.Configuration.AddUserSecrets("7f93188f-fe30-4e6a-918d-8b64e84313a5");
}

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMediatR(config => config.RegisterServicesFromAssembly(AssemblyReference.Assembly));
builder.Services.AddAutoMapper(config => { }, typeof(MappingProfile).Assembly);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Run();
