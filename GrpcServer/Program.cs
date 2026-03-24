using GrpcServer.Hubs;
using GrpcServer.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to support both HTTP/1.1 and HTTP/2
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        // HTTP endpoint for SignalR (frontend)
        serverOptions.ListenLocalhost(5560, listenOptions =>
        {
            listenOptions.Protocols = HttpProtocols.Http1AndHttp2;  // signalR clients like React use HTTP/1.1
        });

        // HTTPS endpoint for gRPC
        serverOptions.ListenLocalhost(5561, listenOptions =>
        {
            listenOptions.Protocols = HttpProtocols.Http2;  // gRPC clients use HTTP/2 and require HTTPS
            listenOptions.UseHttps();
        });
    });
}
else
{
    // Production - AWS ALB handles SSL termination and routing to port 5000
    // ALB routes both SignalR and gRPC traffic to this single endpoint
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(5000, listenOptions =>
        {
            listenOptions.Protocols = HttpProtocols.Http1AndHttp2;  // Support both protocols
        });
    });
}

// Add services to the container
builder.Services.AddGrpc();
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:4000", "http://localhost:5000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();


app.UseCors();
//app.MapControllers();

app.MapGrpcService<EntityClientService>();
app.MapGrpcService<MathsGrpcService>();
app.MapHub<StandardHub>("/StandardHub");

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.Run();
