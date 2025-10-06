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

List<Category> categories = new List<Category>
{
    new Category { cid = 1, name = "Beverages" },
    new Category { cid = 2, name = "Condiments" },
    new Category { cid = 3, name = "Confections" }
};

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

                // --- UPDATE ---
                if (request.Method == "update" && hasId)
                {
                    var idPart = request.Path.Split('/').Last();
                    if (!int.TryParse(idPart, out int pathId))
                    {
                        response = new Response { Status = "4 Bad Request" };
                    }
                    else
                    {
                        try
                        {
                            var body = JsonSerializer.Deserialize<Category>(request.Body);
                            if (body == null)
                            {
                                response = new Response { Status = "Illegal body" };
                            }
                            else
                            {
                                // Find category using path ID, not body.cid
                                var existing = categories.FirstOrDefault(c => c.cid == pathId);
                                if (existing != null)
                                {
                                    existing.name = body.name;
                                    response = new Response
                                    {
                                        Status = "3 updated",
                                        Body = JsonSerializer.Serialize(existing)
                                    };
                                }
                                else
                                {
                                    response = new Response { Status = "5 Not found" };
                                }
                            }
                        }
                        catch
                        {
                            response = new Response { Status = "Illegal body" };
                        }
                    }
                }
                // --- READ ---
                else if (request.Method == "read")
                {
                    if (request.Path == "/api/categories")
                    {
                        response = new Response
                        {
                            Status = "1 Ok",
                            Body = JsonSerializer.Serialize(categories)
                        };
                    }
                    else if (hasId)
                    {
                        if (int.TryParse(request.Path.Split('/').Last(), out int id))
                        {
                            var category = categories.FirstOrDefault(c => c.cid == id);
                            if (category != null)
                            {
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
                        else
                        {
                            response = new Response { Status = "4 Bad Request" };
                        }
                    }
                    else
                    {
                        response = new Response { Status = "4 Bad Request" };
                    }
                }
                // --- ECHO ---




                else if (request.Method == "read")
                {
                    var categories = new List<(int cid, string name)>
    {
        (1, "Beverages"),
        (2, "Condiments"),
        (3, "Confections")
    };

                    if (request.Path == "/api/categories")
                    {
                        response = new Response
                        {
                            Status = "1 Ok",
                            Body = JsonSerializer.Serialize(categories.Select(c => new { cid = c.cid, name = c.name }))
                        };
                    }
                    else if (request.Path.StartsWith("/api/categories/"))
                    {
                        var idPart = request.Path.Split('/').Last();
                        if (int.TryParse(idPart, out int id))
                        {
                            var match = categories.FirstOrDefault(c => c.cid == id);
                            if (match.cid != 0)
                            {
                                response = new Response
                                {
                                    Status = "1 Ok",
                                    Body = JsonSerializer.Serialize(new { cid = match.cid, name = match.name })
                                };
                            }
                            else
                            {
                                response = new Response { Status = "5 Not found" };
                            }
                        }
                        else
                        {
                            response = new Response { Status = "4 Bad Request" };
                        }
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

                // --- CREATE / DELETE placeholders ---

                else if (request.Method == "create" && request.Path == "/api/categories")
                {
                    try
                    {
                        var body = JsonSerializer.Deserialize<Category>(request.Body);
                        if (body == null || string.IsNullOrWhiteSpace(body.name))
                        {
                            response = new Response { Status = "Illegal body" };
                        }
                        else
                        {
                            // Assign new unique ID
                            int newId = categories.Any() ? categories.Max(c => c.cid) + 1 : 1;
                            var newCategory = new Category { cid = newId, name = body.name };
                            categories.Add(newCategory);

                            response = new Response
                            {
                                Status = "2 created",
                                Body = JsonSerializer.Serialize(newCategory)
                            };
                        }
                    }
                    catch
                    {
                        response = new Response { Status = "Illegal body" };
                    }
                }


else if (request.Method == "delete" && request.Path.StartsWith("/api/categories/"))
{
    var idPart = request.Path.Split('/').Last();
    if (!int.TryParse(idPart, out int id))
    {
        response = new Response { Status = "4 Bad Request" };
    }
    else
    {
        var categoryToDelete = categories.FirstOrDefault(c => c.cid == id);
        if (categoryToDelete != null)
        {
            categories.Remove(categoryToDelete);
            response = new Response { Status = "1 Ok" };
        }
        else
        {
            response = new Response { Status = "5 Not found" };
        }
    }
}

                else
                {
                    response = new Response { Status = "4 Bad Request" };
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

// --- Supporting class ---
public class Category
{
    public int cid { get; set; }
    public string name { get; set; }
}
