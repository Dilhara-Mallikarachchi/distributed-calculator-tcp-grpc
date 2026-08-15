using Grpc.Net.Client;
using CalculatorServer;

Console.Write("Enter first number: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Enter second number: ");
double num2 = double.Parse(Console.ReadLine()!);

using var channel = GrpcChannel.ForAddress("http://localhost:5089");
var client = new Calculator.CalculatorClient(channel);

var reply = await client.AddAsync(new AddRequest { Num1 = num1, Num2 = num2 });

Console.WriteLine($"Sum from gRPC server: {reply.Result}");