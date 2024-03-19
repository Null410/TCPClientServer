using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Threading;
using System.Net.Http;

namespace ProtocolLib
{
    public class ServerHelp : CSHelp
    {
        IDatabase database;
        Socket tcpListener;
        ConsoleWrite consoleWrite;
        Registration registration;
        Request request;
        public uint MaxReceiveSize { get; private set; }
        public delegate void ConsoleWrite(string value);
        public delegate void Registration(Socket tcpClient, byte[] data);
        public delegate byte[] Request(int sessionId, byte[] data);
        public ServerHelp(string host, int port, IDatabase database, Request request,
           int receiveTimeout = 15000, ConsoleWrite consoleWrite = null, uint maxReceiveSize = 0,
            Registration registration = null) : base(host, port, receiveTimeout)
        {
            this.database = database;
            //consoleWrite = (string value) => {};
            this.consoleWrite = consoleWrite == null ? Console.WriteLine : consoleWrite;
            this.registration = registration;
            this.request = request;
            MaxReceiveSize = maxReceiveSize;
        }
        public void Start()
        {
            try
            {
                consoleWrite("Подключение к БД... ");
                database.Connect();
                using (tcpListener = getSocket())
                {
                    tcpListener.Bind(new IPEndPoint(IPAddress.Parse(Host), Port));
                    tcpListener.Listen((int)SocketOptionName.MaxConnections);
                    consoleWrite($"Сервер запущен [{tcpListener.LocalEndPoint}]");
                    while (true)
                    {
                        var tcpClient = tcpListener.Accept();
                        _ = Task.Run(() => ProcessUser(tcpClient));
                    }
                }
            }
            catch (SocketException ex)
            {
                if ((ex.SocketErrorCode == SocketError.Interrupted))
                {
                    consoleWrite("Сервер остановлен...");
                    return;
                }
                throw ex;
            }
            catch (Exception ex)
            {
                Stop();
                throw ex;
            }
        }
        void ConsoleWriteEndPoint(EndPoint remoteEndPoint, string message)
        {
            consoleWrite($"{remoteEndPoint}: {message}");
        }
        void ProcessUser(Socket tcpClient)
        {
            var remoteEndPoint = tcpClient.RemoteEndPoint;
            byte[] buffer = new byte[bufferSize];
            try
            {
                byte[] data = Receive(tcpClient, buffer);
                GetAuthCode(ref data, out AuthCode authCode);
                switch(authCode)
                {
                    case AuthCode.Login:
                        consoleWrite($"Запрос аутентификации. Клиент: {remoteEndPoint}");
                        ConsoleWriteEndPoint(remoteEndPoint, TryUserLogin(tcpClient, data, buffer) ? "Аутентифицирован!" : "Не аутентифицирован!");
                        break;
                    case AuthCode.Request:
                        if (request == null) return;
                        consoleWrite($"Запрос данных. Клиент: {remoteEndPoint}");
                        ProcessRequest(tcpClient, data);
                        break;
                    case AuthCode.Register:
                        if (registration == null) return;
                        //consoleWrite($"Запрос на регистрацию. Клиент: {remoteEndPoint}");
                        registration(tcpClient, data);
                        break;
                    default:
                        break;
                }
            }
            catch (SocketException ex)
            {
                ConsoleWriteEndPoint(remoteEndPoint, "Время вышло! " + ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleWriteEndPoint(remoteEndPoint, ex.Message);
                throw ex;
            }
            tcpClient.Shutdown(SocketShutdown.Both);
            tcpClient.Close();
        }
        bool TryUserLogin(Socket tcpClient, byte[] data, byte[] buffer)
        {
            byte[] encrypt = SplitDataAndLogin(data, out string login);
            if (!database.TryGetUser(login, out User user))
            {
                tcpClient.Send(GetByteAuthCode(AuthCode.UserNotFound));
                ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Пользователь не найден");
                return false;
            };
            //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Пользователь найден");
            try
            {
                // Rc + временная метка            
                byte[] decrypt = CryptHelp.DecryptAesToBytes(encrypt, user.Key);
                if (!CheckTimestamp(decrypt))
                {
                    ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Временная метка недействительна");
                    return false;
                }
                //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Временная метка действительна");
                // get Rc
                byte[] Rc = new byte[CryptHelp.AesByteKeySize];
                Array.Copy(decrypt, DateHelp.DateByteSize, Rc, 0, Rc.Length);
                // send Rs
                byte[] Rs = SendRsParams(tcpClient, out byte[] salt, out int iterations, Rc);
                //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Отправил Rs пользователю");
                data = Receive(tcpClient, buffer);
                // get Pbkdf2 key
                byte[] KeyPbkdf2 = CryptHelp.GetKeyPbkdf2(user.Key, salt, iterations);
                // Проверяем подлинность и получаем PK
                if (!CryptHelp.TryGetOtherPK(data, Rs, KeyPbkdf2, out byte[] PK))
                {
                    return false;
                }

                //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Получил публичный ключ пользователя и проверил HMAC");
                // send PK with hmac
                var DH = SendPK(tcpClient, Rc, KeyPbkdf2, true);
                //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Отправил свой публичный ключ");
                
                // get device and app
                data = Receive(tcpClient, buffer);
                byte[] SK = CryptHelp.GetSharedSecret(DH, PK);

                // Write SK to database
                string device = CryptHelp.DecryptAes(data, SK);
                int sessionId = database.WriteSessionKey(user.Id, DateHelp.GetUniversalDateTime(DateTime.Now),
                    device, SK);

                //Send sessionId
                data = CryptHelp.EncryptAes(sessionId, SK);
                tcpClient.Send(data);
            }
            catch(CryptographicException)
            {
                tcpClient.Send(GetByteAuthCode(AuthCode.UserNotAuthenticated));
                //ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, ex.Message);
                return false;
            }
            return true;
        }
        byte[] GetByteAuthCode(AuthCode authCode)
        {
            return new byte[] { (byte)authCode };
        }
        byte[] SplitDataAndLogin(byte[] data, out string login)
        {
            int loginLen = (int)data[0];
            byte[] tmp = new byte[loginLen];
            Array.Copy(data, 1, tmp, 0, tmp.Length);
            login = DataHelp.GetString(tmp);

            byte[] encrypt = new byte[data.Length - loginLen - 1];
            Array.Copy(data, loginLen + 1, encrypt, 0, encrypt.Length);
            return encrypt;
        }
        bool CheckTimestamp(byte[] data)
        {
            byte[] dateBytes = new byte[DateHelp.DateByteSize];//data.Length - CryptHelp.AesByteKeySize];
            Array.Copy(data, dateBytes, dateBytes.Length);
            if (!DateHelp.TryGetDateFromBytes(dateBytes, out DateTime date))
            {
                return false;
            }
            return DateHelp.CompareTime(date, DateTime.Now);
        }
        byte[] SendRsParams(Socket tcpClient, out byte[] salt, out int iterations, byte[] Rc)
        {
            CryptHelp.GetRandomBytes(out salt);
            iterations = CryptHelp.GetRandIterations();
            byte[] Rs = DataHelp.CombineArrays(salt, BitConverter.GetBytes(iterations));
            byte[] toSend = CryptHelp.EncryptAes(Rs, key: Rc);
            AddAuthCode(ref toSend, AuthCode.UserFound);
            tcpClient.Send(toSend);
            return Rs;
        }
        public bool AddUser(string login, string password)
        {
            return database.TryAddUser(login, CryptHelp.GetHSP(login, password));
        }
        void ProcessRequest(Socket tcpClient, byte[] data)
        {
            try
            {
                int sessionId = DataHelp.SplitSessionId(ref data);
                if (!database.TryGetSessionKey(sessionId, out Session session))
                {
                    tcpClient.Send(GetByteAuthCode(AuthCode.UserNotAuthenticated));
                    return;
                };

                byte[] decrypt = CryptHelp.DecryptAesToBytes(data, session.Key);
                if (!CheckTimestamp(decrypt))
                {
                    ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, "Временная метка недействительна");
                    return;
                }
                // Send random bytes
                CryptHelp.GetRandomBytes(out byte[] Rand);
                byte[] encrypt = CryptHelp.EncryptAes(Rand, session.Key);
                AddAuthCode(ref encrypt, AuthCode.UserFound);
                tcpClient.Send(encrypt);
                // Receive request
                byte[] buffer = new byte[bufferSize];
                ReceiveCode code = ReceiveData(tcpClient, out decrypt, buffer, session.Key, Rand);
                // данные неверные, повреждены и/или неверный hmac пакета 
                if (code != ReceiveCode.Received)
                {
                    ConsoleWriteEndPoint(tcpClient.RemoteEndPoint, $"Запрос отклонён! {Enum.GetName(typeof(ReceiveCode), code)}" );
                    return;
                }
                byte[] responce = request(session.Id, decrypt);
                SendData(tcpClient, session.Key, responce != null ? responce : new byte[0]);
            }
            catch (CryptographicException e)
            {
                return;
            }
        }
        public void Stop()
        {
            consoleWrite("Остановка сервера...");
            if (tcpListener != null)
            {
                //tcpListener.Shutdown(SocketShutdown.Both);
                tcpListener.Close();
            }
            database?.Disconnect();
        }
    }
}
