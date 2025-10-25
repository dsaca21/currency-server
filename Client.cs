using System;
using System.Net.Sockets;
using System.Text;

class CurrencyClient
{
    private const int Port = 6000;
    private const string ServerAddress = "127.0.0.1";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("клиент запущен. введите 'exit' для выхода.");

        try
        {
            using TcpClient client = new TcpClient(ServerAddress, Port);
            using NetworkStream stream = client.GetStream();

            while (true)
            {
                Console.Write("\nвведите две валюты (например: USD EUR): ");
                string request = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(request))
                    continue;

                if (request.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    byte[] exitMsg = Encoding.UTF8.GetBytes("exit");
                    stream.Write(exitMsg, 0, exitMsg.Length);
                    break;
                }

                byte[] buffer = Encoding.UTF8.GetBytes(request);
                stream.Write(buffer, 0, buffer.Length);

                byte[] responseBuffer = new byte[256];
                int bytesRead = stream.Read(responseBuffer, 0, responseBuffer.Length);
                string response = Encoding.UTF8.GetString(responseBuffer, 0, bytesRead);

                Console.WriteLine($"ответ от сервера: {response}");
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"ошибка подключения: {ex.Message}");
        }
    }
}
