using System.Net;
using System.Net.Sockets;
using System.Text;

TcpListener listener = new TcpListener(IPAddress.Any, 5000);
listener.Start();
Console.WriteLine("TCP Calculator Server started on port 5000...");

while (true)
{
    using TcpClient client = listener.AcceptTcpClient();
    Console.WriteLine("Client connected: " + client.Client.RemoteEndPoint);

    using NetworkStream stream = client.GetStream();
    byte[] buffer = new byte[1024];
    int bytesRead = stream.Read(buffer, 0, buffer.Length);

    // Expecting "num1,num2"
    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
    Console.WriteLine("Received: " + request);

    string[] parts = request.Split(',');
    double a = double.Parse(parts[0]);
    double b = double.Parse(parts[1]);
    double sum = a + b;

    string response = sum.ToString();
    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
    stream.Write(responseBytes, 0, responseBytes.Length);

    Console.WriteLine("Sent result: " + response);
}