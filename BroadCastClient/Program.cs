using System.Net.Sockets;
using System.Text;

class BroadcastClient
{
    static void Main()
    {
        Console.Write("Server IP-ni daxil et (default : məs: 127.0.0.1): ");
        string ip = Console.ReadLine();
        TcpClient client = new TcpClient(ip, 5000);
        NetworkStream stream = client.GetStream();

        Console.Write("Adınızı daxil edin: ");
        string name = Console.ReadLine();

        Console.WriteLine("Servere qoşuldun. Mesaj yaz, ENTER bas.");

        Thread receiveThread = new Thread(() =>
        {
            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine(message);
                }
            }
            catch
            {
                Console.WriteLine("Serverle elaqe kesildi.");
            }
        });
        receiveThread.Start();

        while (true)
        {
            string msg = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(msg)) continue;

            string fullMsg = $"{name}: {msg}";
            byte[] data = Encoding.UTF8.GetBytes(fullMsg);
            stream.Write(data, 0, data.Length);
        }
    }
}
