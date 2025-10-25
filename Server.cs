using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class CurrencyServer
{
    private static readonly int Port = 6000;
    private static readonly string LogFile = "server_log.txt";

    private static readonly Dictionary<string, double> Rates = new Dictionary<string, double>
    {
        { "USD", 1.0 },
        { "EUR", 0.93 },
        { "GBP", 0.80 },
        { "JPY", 149.5 },
        { "UAH", 41.2 }
    };

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, Port);
        server.Start();

        Console.WriteLine($"сервер запущен на порту {Port}...");
        Log("СЕРВЕР ЗАПУЩЕН\n");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Task.Run(() => HandleClient(client));
        }
    }

    static void HandleClient(TcpClient client)
    {
        string clientEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "неизвестный клиент";
        Log($"клиент подключился: {clientEndPoint} | время: {DateTime.Now}");

        try
        {
            using NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[256];
            int bytesRead;

            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                if (request.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                string response = ProcessRequest(request);
                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(responseBytes, 0, responseBytes.Length);
                Log($"запрос: {request} | ответ: {response}");
            }
        }
        catch (Exception ex)
        {
            Log($"ошибка клиента {clientEndPoint}: {ex.Message}");
        }
        finally
        {
            Log($"клиент отключился: {clientEndPoint} | время: {DateTime.Now}\n");
            client.Close();
        }
    }

    static string ProcessRequest(string request)
    {
        string[] parts = request.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
            return "ошибка формата. Используйте: USD EUR";

        string from = parts[0].ToUpper();
        string to = parts[1].ToUpper();

        if (!Rates.ContainsKey(from) || !Rates.ContainsKey(to))
            return "неизвестная валюта.";

        double rate = Rates[to] / Rates[from];
        return $"1 {from} = {rate:F4} {to}";
    }

    static void Log(string message)
    {
        string logLine = $"{DateTime.Now:G} | {message}";
        Console.WriteLine(logLine);
        File.AppendAllText(LogFile, logLine + Environment.NewLine);
    }
}
