using GrpcClient.Config;
using GrpcClient.Extensions;
using GrpcClient.Services;

//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();

builder.Services.ConfigureAppSettings();
builder.Services.AddSingleton<GrpcChannelProvider>();
builder.Services.AddSingleton<EntityClientService>();
builder.Services.AddSingleton<MathsClientService>();
builder.Services.AddCors();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddMvc(mvcOptions => mvcOptions.EnableEndpointRouting = false).AddNewtonsoftJson();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var appSettings = app.Services.GetService<AppSettings>();
if (appSettings != null)
{
    app.UseCors(
        options => options.WithOrigins(appSettings.AllowedOrigins).AllowAnyMethod().AllowAnyHeader()
    );
}

// To allow Kubinetes health checks to be performed on the service.
app.UseHealthChecks("/health");

//app.UseHttpsRedirection();
app.MapControllers();

app.Run();
