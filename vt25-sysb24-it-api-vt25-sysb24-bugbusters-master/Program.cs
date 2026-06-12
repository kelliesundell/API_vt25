using Scalar.AspNetCore;
using Informatics.ApiStudioGainz.Contexts;
using Microsoft.EntityFrameworkCore;
using Informatics.ApiStudioGainz.Services;
using Informatics.ApiStudioGainz.Interfaces;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StudioGainzContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StudioGainzDatabase")));
    builder.Services.AddScoped<IClientService, ClientService>();
    builder.Services.AddScoped<ITrainerService, TrainerService>();
    builder.Services.AddScoped<ITrainingPlanService, TrainingPlanService>();
    builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
        .WithTitle ("Weather Forecast API")
        .WithDownloadButton (true)
        .WithTheme (ScalarTheme.Purple)
        .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Axios);
    });
}
app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

app.Run();
