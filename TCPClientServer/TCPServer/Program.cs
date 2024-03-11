using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace TCPServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (Socket tcpListener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                try
                {
                    tcpListener.ReceiveTimeout = 30000;
                    tcpListener.Bind(new IPEndPoint(IPAddress.Any, 8888));
                    tcpListener.Listen((int)SocketOptionName.MaxConnections);    // запускаем сервер
                    Console.WriteLine("Сервер запущен. Ожидание подключений... ");

                    while (true)
                    {
                        // получаем подключение в виде TcpClient
                        var tcpClient = tcpListener.Accept();

                        // создаем новую задачу для обслуживания нового клиента
                        _ = Task.Run(() => ProcessClientAsync1(tcpClient));
                        // вместо задач можно использовать стандартный Thread
                        // new Thread(async ()=> await ProcessClientAsync(tcpClient)).Start();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }                
        }

        static void ProcessClientAsync(Socket tcpClient)
        {
            Console.WriteLine($"Клиент: {tcpClient.RemoteEndPoint}");
            // буфер для накопления входящих данных
            byte[] buffer = new byte[2048];
            byte[] bytesRead;
            while (true)
            {
                try
                {
                    var count = tcpClient.Receive(buffer);
                    if (count == 0)
                    {
                        break;
                    }
                    bytesRead = new byte[count];
                    Array.Copy(buffer, bytesRead, bytesRead.Length);
                }
                catch(SocketException ex)
                {
                    Console.WriteLine("Время вышло! " + ex.Message);
                    break;
                }
                
                var word = Encoding.Default.GetString(bytesRead);
                // если прислан маркер окончания взаимодействия,
                // выходим из цикла и завершаем взаимодействие с клиентом
                //if (word == "END") break;
                Console.WriteLine($"Клиент {tcpClient.RemoteEndPoint} прислал {word} ({word.Length})");
               
                // отправляем перевод слова из словаря
                tcpClient.Send(Encoding.Default.GetBytes(word));
                
            }
            tcpClient.Shutdown(SocketShutdown.Both);
            tcpClient.Close();
        }
        static void WriteBytes(string str, byte[] e)
        {
            Console.WriteLine(str);
            for (int i = 0; i < e.Length; ++i)
            {
                Console.Write(e[i] + " ");
            }
            Console.WriteLine();
        }
        static void ProcessClientAsync1(Socket tcpClient)
        {
            Console.WriteLine($"Клиент: {tcpClient.RemoteEndPoint}");
            // буфер для накопления входящих данных
            byte[] buffer = new byte[2048];
            byte[] bytesRead;
            while (true)
            {
                try
                {
                    /*//pk
                    var count = tcpClient.Receive(buffer);
                    if (count == 0)
                    {
                        break;
                    }
                    bytesRead = new byte[count];
                    Array.Copy(buffer, bytesRead, bytesRead.Length);

                    var DH1 = getDH();
                    var pk1 = DH1.PublicKey.ToByteArray();
                    
                    byte[] sharedSecret1 = DH1.DeriveKeyMaterial(CngKey.Import(bytesRead, CngKeyBlobFormat.EccPublicBlob));

                    Console.WriteLine($"Клиент {tcpClient.RemoteEndPoint}: общий ключ {sharedSecret1} ({sharedSecret1.Length})");

                    tcpClient.Send(pk1);

                    count = tcpClient.Receive(buffer);
                    bytesRead = new byte[count];
                    Array.Copy(buffer, bytesRead, bytesRead.Length);
                    WriteBytes("Общий ключ", sharedSecret1);
                    tcpClient.Send(sharedSecret1);
                    Console.WriteLine(sharedSecret1.SequenceEqual(bytesRead));*/

                }
                catch (SocketException ex)
                {
                    Console.WriteLine("Время вышло! " + ex.Message);
                    break;
                }

                

            }
            tcpClient.Shutdown(SocketShutdown.Both);
            tcpClient.Close();
        }
    }
}
