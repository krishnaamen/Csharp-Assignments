using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;

int port = 5000;
var server = new TcpListener(IPAddress.Loopback, port);
server.Start();

Console.WriteLine($"Server is running on port {port}");

while (true)
{
    TcpClient client = server.AcceptTcpClient();
    Console.WriteLine("client is Running...");
    HandleClient(client);
}
void HandleClient(TcpClient client)
{
    var stream = client.GetStream();
    var msg = "Hello from Server. This is a server connecting to the client";


 // converts in to bytes
    stream.Write(Encoding.UTF8.GetBytes(msg));
}

