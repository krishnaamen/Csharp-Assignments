using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Linq;
using Assignment3;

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

    try
    {
        byte[] buffer = new byte[4096];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);
        if (bytesRead == 0)
        {
            Console.WriteLine("No data received.");
            client.Close();
            return;
        }

        string requestJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Received: {requestJson}");

        var request = JsonSerializer.Deserialize<Request>(
            requestJson,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );

        Response response;

        var validMethods = new[] { "create", "read", "update", "delete", "echo" };
         if (string.IsNullOrWhiteSpace(request?.Date))
            {
                response = new Response { Status = "Missing date" };
            }
            else if (!long.TryParse(request.Date, out _))
            {
                response = new Response { Status = "Illegal date" };
            }
        else if (string.IsNullOrWhiteSpace(request?.Method) || !validMethods.Contains(request.Method))
        {
            response = new Response { Status = "Illegal method" };
        }
        else if (string.IsNullOrWhiteSpace(request.Path))
        {
            response = new Response { Status = "Missing path" };
        }
        else if ((request.Method == "create" || request.Method == "update" || request.Method == "echo")
                && string.IsNullOrWhiteSpace(request.Body))
        {
            response = new Response { Status = "Missing body" };
        }

        else if (request.Path != "/api/xxx")
        {
            response = new Response { Status = "5 Not found" };
        }
        else
        {
            response = new Response { Status = "1 Ok" };
        }

        string responseJson = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
        var utf8NoBom = new UTF8Encoding(false);
        var writer = new StreamWriter(stream, utf8NoBom) { AutoFlush = true };
        writer.Write(responseJson);
        writer.Flush();

        Console.WriteLine($"Sent: {responseJson}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        stream.Close();
        client.Close();
        Console.WriteLine("connection closed.........");
    }
}


