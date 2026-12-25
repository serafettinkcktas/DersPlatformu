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
// token yoksa (401) ya da rol uymuyorsa (403) cevap yine ProblemDetails donsun
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    if (context.ProblemDetails.Status == StatusCodes.Status401Unauthorized)
    {
        context.ProblemDetails.Title = "Yetkisiz";
        context.ProblemDetails.Detail = "Bu işlem için giriş yapmalısınız.";
    }
    else if (context.ProblemDetails.Status == StatusCodes.Status403Forbidden)
    {
        context.ProblemDetails.Title = "Erişim engellendi";
        context.ProblemDetails.Detail = "Bu işlem için yetkiniz yok.";
    }
});
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
    options.AddPolicy("DevelopmentFrontend", policy => policy
        .WithOrigins("http://localhost:8081", "http://127.0.0.1:8081")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentFrontend");
    app.MapOpenApi();       
    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.CreateFirstAdminAsync();

app.Run();