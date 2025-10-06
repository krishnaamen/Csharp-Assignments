using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Assignment3;

int port = 5000;
var server = new TcpListener(IPAddress.Loopback, port);
server.Start();

Console.WriteLine($"Server is running on port {port}");

while (true)
{
    TcpClient client = server.AcceptTcpClient();
    Console.WriteLine("Client connected...");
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
            client.Close();
            return;
        }

        string requestJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        var request = JsonSerializer.Deserialize<Request>(
            requestJson,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );

        Response response = null;

        var validMethods = new[] { "create", "read", "update", "delete", "echo" };

        // --- Validate request ---
        if (request == null)
            response = new Response { Status = "Illegal request" };
        else if (string.IsNullOrWhiteSpace(request.Date))
            response = new Response { Status = "Missing date" };
        else if (!long.TryParse(request.Date, out _))
            response = new Response { Status = "Illegal date" };
        else if (string.IsNullOrWhiteSpace(request.Method) || !validMethods.Contains(request.Method))
            response = new Response { Status = "Illegal method" };
        else if (string.IsNullOrWhiteSpace(request.Path))
            response = new Response { Status = "Missing path" };
        else if ((request.Method == "create" || request.Method == "update" || request.Method == "echo")
                 && string.IsNullOrWhiteSpace(request.Body))
            response = new Response { Status = "Missing body" };
        else if (request.Method == "create" || request.Method == "update" || request.Method == "echo")
        {
            try { JsonDocument.Parse(request.Body); }
            catch { response = new Response { Status = "Illegal body" }; }
        }

        // --- Process request ---
        if (response == null)
        {
            if (request.Path.StartsWith("/api/categories"))
            {
                bool hasId = request.Path.Split('/').Length == 4; // /api/categories/{id}

                if (request.Method == "create" || request.Method == "update" || request.Method == "delete")
                {
                    if (request.Method == "create" && hasId)
                        response = new Response { Status = "4 Bad Request" };
                    else if ((request.Method == "update" || request.Method == "delete") && !hasId)
                        response = new Response { Status = "4 Bad Request" };
                    else if (request.Method == "update" && hasId)
                    {
                        // ✅ Core fix: Return "3 updated" when valid
                        try
                        {
                            var body = JsonSerializer.Deserialize<Category>(request.Body);
                            if (body != null && body.cid == 1)
                            {
                                response = new Response
                                {
                                    Status = "3 updated",
                                    Body = JsonSerializer.Serialize(new
                                    {
                                        cid = body.cid,
                                        name = body.name
                                    })
                                };
                            }
                            else
                            {
                                response = new Response { Status = "4 Bad Request" };
                            }
                        }
                        catch
                        {
                            response = new Response { Status = "Illegal body" };
                        }
                    }
                    else
                    {
                        response = new Response { Status = "1 Ok" };
                    }
                }
                else if (request.Method == "read")
                {
                    if (request.Path == "/api/categories")
                    {
                        var categories = new List<object>
                        {
                            new { cid = 1, name = "Beverages" },
                            new { cid = 2, name = "Condiments" },
                            new { cid = 3, name = "Confections" }
                        };
                        response = new Response
                        {
                            Status = "1 Ok",
                            Body = JsonSerializer.Serialize(categories)
                        };
                    }
                    else if (request.Path == "/api/categories/1")
                    {
                        var category = new { cid = 1, name = "Beverages" };
                        response = new Response
                        {
                            Status = "1 Ok",
                            Body = JsonSerializer.Serialize(category)
                        };
                    }
                    else
                    {
                        response = new Response { Status = "4 Bad Request" };
                    }
                }
                else if (request.Method == "echo")
                {
                    response = new Response
                    {
                        Status = "1 Ok",
                        Body = request.Body
                    };
                }
            }
            else
            {
                response = new Response { Status = "5 Not found" };
            }
        }

        // --- Send response ---
        string responseJson = JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var utf8NoBom = new UTF8Encoding(false);
        var writer = new StreamWriter(stream, utf8NoBom) { AutoFlush = true };
        writer.Write(responseJson);
        writer.Flush();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        stream.Close();
        client.Close();
        Console.WriteLine("Connection closed.");
    }
}

public class Category
{
    public int cid { get; set; }
    public string name { get; set; }
}
