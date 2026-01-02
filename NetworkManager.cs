using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MazeGame
{
    public class NetworkManager
    {
        private TcpClient client;
        private NetworkStream stream;

        // Для сервера: чекаємо підключення
        public async Task WaitForPlayer()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 8888);
            listener.Start();
            client = await listener.AcceptTcpClientAsync();
            stream = client.GetStream();
        }

        // Для клієнта: підключаємось до сервера
        public async Task ConnectToServer(string ip)
        {
            client = new TcpClient();
            await client.ConnectAsync(ip, 8888);
            stream = client.GetStream();
        }

        // Відправка даних (лабіринту або ходу)
        public async Task SendData(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data + "<EOF>");
            await stream.WriteAsync(bytes, 0, bytes.Length);
        }

        // Читання даних
        public async Task<string> ReceiveData()
        {
            byte[] buffer = new byte[8192];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Size);
            return Encoding.UTF8.GetString(buffer, 0, bytesRead).Replace("<EOF>", "");
        }
    }
}