using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static ProtocolLib.ClientHelp;

namespace ProtocolLib
{
    public abstract class CSHelp
    {
        protected static readonly int bufferSize = 1024;
        protected static readonly int dataPartSize = bufferSize / 2;
        protected readonly int receiveTimeout;
        public Settings ServerSettings { get; protected set; }
        protected CSHelp(Settings serverSettings, int receiveTimeout) 
        {
            ServerSettings = serverSettings;
            this.receiveTimeout = receiveTimeout;
        }
        protected CSHelp(string host, int port, int receiveTimeout) : this(new Settings(host, port), receiveTimeout) { }

        protected byte[] Receive(Socket tcpClient, byte[] buffer)
        {
            int count = tcpClient.Receive(buffer);
            if (count == 0)
            {
                throw new Exception("Данные не получены!");
            }
            byte[] bytesRead = new byte[count];
            Array.Copy(buffer, bytesRead, bytesRead.Length);
            return bytesRead;
        }
        protected ECDiffieHellmanCng SendPK(Socket tcpSocket, byte[] R, byte[] KeyPbkdf2, bool addAuthCode = false)
        {
            ECDiffieHellmanCng DH = CryptHelp.GetDH();
            byte[] PK = DH.PublicKey.ToByteArray();
            byte[] toHmac = DataHelp.CombineArrays(PK, R);
            // hmac
            byte[] hmac = CryptHelp.ComputeHMAC(toHmac, KeyPbkdf2);
            //send PK
            byte[] toSend = DataHelp.CombineArrays(PK, hmac);
            if (addAuthCode)
            {
                AddAuthCode(ref toSend, AuthCode.Success);
            }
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
            if (data.Length < 1)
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
            byte[] tmp = new byte[data.Length + 1];
            tmp[0] = code;
            Array.Copy(data, 0, tmp, 1, data.Length);
            data = tmp;
        }
        /*public static string LoginCode(AuthCode authCode)
        {
            switch (authCode)
            {
                case AuthCode.Success:
                    return "Пользователь аутентфицирован!";
                case AuthCode.UserNotFound:
                    return "Пользователь не найден!";
                case AuthCode.UserNotAuthenticated:
                    return "Пользователь не аутентфицирован!";
                default:
                    return "Что-то пошло не так!";
            }
        }*/
        public delegate void SetProgress(int per);
        protected void SendData(Socket tcpSocket, byte[] SK, byte[] data, byte[] Rs = null, SetProgress setProgress = null)
        {
            if (setProgress == null) setProgress = (int per) => { };
            using (var ms = new MemoryStream(data))
            {
                byte[] buffer = new byte[Math.Min(data.Length, dataPartSize)];
                ms.Read(buffer, 0, buffer.Length);
                byte[] encrypt = CryptHelp.EncryptPackage(buffer, SK, data.Length, Rs);
                tcpSocket.Send(DataHelp.AddDataSize(encrypt));
                // send left data if need
                int countLeft;
                while ((countLeft = (int)(ms.Length - ms.Position)) > 0)
                {
                    buffer = new byte[Math.Min(countLeft, dataPartSize)];
                    ms.Read(buffer, 0, buffer.Length);
                    encrypt = CryptHelp.EncryptPackage(buffer, SK, Rs);
                    tcpSocket.Send(DataHelp.AddDataSize(encrypt), SocketFlags.Partial);
                    //int per = (int)((double)ms.Position/ms.Length * 100f);
                    setProgress(countLeft);
                }
            }
        }
        protected ReceiveCode ReceiveData(Socket tcpSocket, out byte[] data,
            byte[] buffer, byte[] SK, SetProgress setProgress = null, byte[] Rs = null, int maxReceiveSize = 0)
        {
            if (setProgress == null) setProgress = (int per) => { };
            data = null;
            ReceiveCode receiveCode= tryReceivePackageData(tcpSocket, out data, buffer, SK, Rs);
            if (receiveCode != ReceiveCode.Received)
            {
                return receiveCode;
            }
            // Общий размер данных
            int allDataSize = DataHelp.SplitDataSize(ref data);
            if (maxReceiveSize > 0 && allDataSize > maxReceiveSize)
            {
                return ReceiveCode.WrongDataLength;
            }
            if (data.Length == allDataSize)
            {
                return receiveCode;
            }
            byte[] allData = new byte[allDataSize];
            data.CopyTo(allData, 0);
            int offset = data.Length;
            int byteLeft;
            // пока не все данные получены
            while ((byteLeft = allDataSize - offset) > 0)
            {
                receiveCode = tryReceivePackageData(tcpSocket, out data, buffer, SK, Rs);
                if (receiveCode != ReceiveCode.Received)
                {
                    data = allData;
                    return receiveCode;
                }
                data.CopyTo(allData, offset);
                offset += data.Length;
                setProgress(byteLeft);
            }
            data = allData;
            return receiveCode;
        }
        ReceiveCode tryReceivePackageData(Socket tcpSocket, out byte[] data,
            byte[] buffer, byte[] SK, byte[] Rs = null)
        {
            data = null;
            if (!tryGetPackageData(tcpSocket, out byte[] package, buffer, SK))
            {
                return ReceiveCode.WrongPackageSize;
            }
            if (!CryptHelp.CheckDecryptPackage(package, SK, out data, Rs))
            {
                return ReceiveCode.WrongPackageHASH;
            }
            return ReceiveCode.Received;
        }
        bool tryGetPackageData(Socket tcpSocket, out byte[] package, byte[] buffer, byte[] SK, int maxPackageSize = 2048)
        {
            // package size\data
            int packageSize = receivePackageSize(tcpSocket);//DataHelp.SplitDataSize(ref data);
            // размер пакета больше части данных + обёртка
            if (packageSize > maxPackageSize)
            {
                package = null;
                return false;
            }
            package = new byte[packageSize];
            int offset = 0;
            int byteLeft;
            while ((byteLeft = packageSize - offset) > 0)
            {
                int count = tcpSocket.Receive(package, offset: offset, size: Math.Min(bufferSize, byteLeft), SocketFlags.Partial);
                offset += count;
            }
            return true;
        }
        int receivePackageSize(Socket tcpSocket)
        {
            byte[] byteSize = new byte[sizeof(Int32)];
            tcpSocket.Receive(byteSize, offset:0, byteSize.Length, SocketFlags.None);
            return BitConverter.ToInt32(byteSize, 0);
        }
        protected void SplitChangeRequest(byte[] data, out byte[] value, out byte[] R)
        {
            R = new byte[CryptHelp.RByteSize];
            value = new byte[data.Length - R.Length];
            Array.Copy(data, value.Length, R, 0, R.Length);
            Array.Copy(data, value, value.Length);
        }
    }
    
    public enum AuthCode
    {
        Login,
        Request,

        Success,
        UserFound,
        UserNotFound,
        UserNotAuthenticated,

        ServerWrongData,
        ServerNotAuthenticated,

        ChangeSessionKey
    }
    public enum ReceiveCode
    {
        Received,
        WrongPackageSize,
        WrongPackageHASH,
        WrongDataLength
    }
}
