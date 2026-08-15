using System.Net.Sockets;
using System.Text;

Console.Write("Enter first number: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Enter second number: ");
double num2 = double.Parse(Console.ReadLine()!);

using TcpClient client = new TcpClient("127.0.0.1", 5000);
using NetworkStream stream = client.GetStream();

string message = $"{num1},{num2}";
byte[] data = Encoding.UTF8.GetBytes(message);
stream.Write(data, 0, data.Length);

byte[] buffer = new byte[1024];
int bytesRead = stream.Read(buffer, 0, buffer.Length);
string result = Encoding.UTF8.GetString(buffer, 0, bytesRead);

Console.WriteLine($"Sum from server: {result}");