using ProtocolLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TCPClient
{
    internal class Program
    {
        static void WriteBytes(string str, byte[] e)
        {
            Console.WriteLine(str);
            for (int i = 0; i < e.Length; ++i)
            {
                Console.Write(e[i] + " ");
            }
            Console.WriteLine();
        }
        static ECDiffieHellmanCng getDH()
        {
            var DH = new ECDiffieHellmanCng(256)
            {
                KeyDerivationFunction = ECDiffieHellmanKeyDerivationFunction.Hash,
                HashAlgorithm = CngAlgorithm.Sha256
               
            };
            return DH;
        }
        static void Main(string[] args)
        {
            Console.ReadKey();
            using (var tcpClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                try
                {
                    tcpClient.Connect("127.0.0.1", 8888);
                    byte[] buffer = new byte[2048];
                    byte[] bytesRead;

                    var DH = getDH();
                    var pk = DH.PublicKey.ToByteArray();
                    tcpClient.Send(pk);
                    // считываем данные до конечного символа
                    var count = tcpClient.Receive(buffer);
                    bytesRead = new byte[count];
                    Array.Copy(buffer, bytesRead, bytesRead.Length);
                    byte[] sharedSecret = DH.DeriveKeyMaterial(CngKey.Import(bytesRead, CngKeyBlobFormat.EccPublicBlob));
                    WriteBytes("Общий ключ", sharedSecret);

                    tcpClient.Send(sharedSecret);
                    count = tcpClient.Receive(buffer);
                    bytesRead = new byte[count];
                    Array.Copy(buffer, bytesRead, bytesRead.Length);
                    Console.WriteLine(sharedSecret.SequenceEqual(bytesRead));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadKey();
            }
        }
        static string getStr(int s = 1, int n = 2048)
        {
            StringBuilder sb = new StringBuilder(n);
            for (int i = 1; i <= n; ++i)
            {
                sb.Append(s);
            }
            return sb.ToString();
        }
    }
}
