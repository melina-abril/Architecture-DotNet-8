using System.Text.Json;
using System.Text.Json.Serialization;
using App.Shared;
using App.Shared.Errors;
using App.Shared.Persistence;
using App.Shared.Security;
using App.Shared.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// FIJO. Los servicios y repositorios de los módulos se registran solos (ModuleRegistration): no hace falta tocar este archivo.
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options => options.ModelBinderProviders.Insert(0, new EnumModelBinder()))
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)))
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = ValidationProblems.Create);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSession(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddModules();
builder.Services.AddExceptionHandler<ProblemExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .SetIsOriginAllowed(origin => CorsOrigins.IsAllowed(origin, builder.Configuration["FrontUrl"]))
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
