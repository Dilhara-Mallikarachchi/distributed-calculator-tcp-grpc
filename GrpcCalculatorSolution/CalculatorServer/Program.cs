using CalculatorServer.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();

var app = builder.Build();
app.MapGrpcService<CalculatorService>();
app.MapGet("/", () => "gRPC Calculator server is running.");

app.Run();