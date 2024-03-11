using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public abstract class CSHelp
    {
        protected readonly int byfferSize = 1024;
        protected readonly int receiveTimeout;
        public string Host { get; protected set; }
        public int Port { get; protected set; }
        protected CSHelp(string host, int port, int receiveTimeout)
        {
            Host = host;
            Port = port;
            this.receiveTimeout = receiveTimeout;
        }
        protected byte[] Receive(Socket tcpClient, byte[] buffer)
        {
            int count = tcpClient.Receive(buffer);
            byte[] bytesRead = new byte[count];
            Array.Copy(buffer, bytesRead, bytesRead.Length);
            return bytesRead;
        }
        protected ECDiffieHellmanCng SendPK(Socket tcpSocket, byte[] R, byte[] KeyPbkdf2)
        {
            ECDiffieHellmanCng DH = CryptHelp.GetDH();
            byte[] PK = DH.PublicKey.ToByteArray();
            byte[] toHmac = CryptHelp.CombineArrays(PK, R);
            // hmac
            byte[] hmac = CryptHelp.ComputeHMAC(toHmac, KeyPbkdf2);
            //send PK
            byte[] toSend = CryptHelp.CombineArrays(PK, hmac);
            tcpSocket.Send(toSend);
            return DH;
        }
        protected Socket getSocket() 
        {
            return new Socket(AddressFamily.InterNetwork, SocketType.Stream,
                ProtocolType.Tcp) { ReceiveTimeout = receiveTimeout};
        }
        protected void GetAuthCode(ref byte[] data, out AuthCode authCode)
        {
            if (data.Length <= 1)
            {
                authCode = AuthCode.ServerWrongData;
                return;
            }
            authCode = (AuthCode)data[0];
            byte[] tmp = new byte[data.Length - 1];
            Array.Copy(data, 1, tmp, 0, tmp.Length);
            data = tmp;
        }
        protected void AddAuthCode(ref byte[] data, AuthCode authCode)
        {
            byte code = (byte)authCode;
            if (data.Length == 0)
            {
                data = new byte[] { code };
                return;
            }
            byte[] tmp = new byte[data.Length + 1];
            tmp[0] = code;
            Array.Copy(data, 0, tmp, 1, data.Length);
            data = tmp;
        }
    }
    public enum AuthCode
    {
        Login,
        Request,
        Success,
        UserFound,
        UserNotFound,
        UserWrongData,
        UserNotAuthenticated,
        ServerWrongData,
        ServerNotAuthenticated
    }
}
