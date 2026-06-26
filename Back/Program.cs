using Neo4j.Driver;
using Back.Models;
using Microsoft.Extensions.Options;
using Back.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Neo4jSettings>(builder.Configuration.GetSection("Neo4jSettings"));

builder.Services.AddSingleton<IDriver>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<Neo4jSettings>>().Value;
    return GraphDatabase.Driver(settings.Uri, AuthTokens.Basic(settings.Username, settings.Password));
});

builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<MaterijalService>();
builder.Services.AddScoped<PredmetService>();
builder.Services.AddScoped<OblastService>();
builder.Services.AddScoped<PreporukaService>();
builder.Services.AddScoped<IspitService>();
builder.Services.AddScoped<PredispitneObavezeService>();
builder.Services.AddScoped<AdminService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Neo4j API");
    });
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
