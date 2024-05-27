using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public class ClientHelp: CSHelp
    {
        public string Device { get; private set; }
        public ClientHelp(Settings serverSettings, string device,int receiveTimeout = 15000) : base(serverSettings, receiveTimeout)
        {
            Device = device;
        }
        public ClientHelp(string host, int port, string device, int receiveTimeout = 15000) : this(new Settings(host, port), device, receiveTimeout) { }

        public AuthCode TryLogin(string login, string password, out byte[] SK, out int sessionId)
        {
            AuthCode authCode;
            SK = null;
            sessionId = -1;
            using (var tcpClient = getSocket())
            {
                try
                {
                    tcpClient.Connect(ServerSettings.Host, ServerSettings.Port);
                    byte[] buffer = new byte[bufferSize];

                    byte[] HSP = CryptHelp.GetHSP(login, password);
                    //send login
                    byte[] Rc = SendLogin(tcpClient, login, HSP);

                    //receive and decrypt Rs
                    byte[] data = Receive(tcpClient, buffer);
                    GetAuthCode(ref data, out authCode);
                    if (authCode != AuthCode.UserFound)
                    {
                        return authCode;
                    }

                    byte[] Rs = CryptHelp.DecryptAesToBytes(data, Rc);
                    // get salt and iterations from Rs
                    GetRsParams(Rs, out byte[] salt, out int iterations);
                    // get Pbkdf2 key
                    byte[] KeyPbkdf2 = CryptHelp.GetKeyPbkdf2(HSP, salt, iterations);

                    // send PK with hmac
                    var DH = SendPK(tcpClient, Rs, KeyPbkdf2);
                    var pk = DH.PublicKey.ToByteArray();
                    // receive server PK with hmac
                    data = Receive(tcpClient, buffer);
                    GetAuthCode(ref data, out authCode);
                    if (authCode != AuthCode.Success)
                    {
                        return authCode;
                    }
                    // get SK
                    if (!CryptHelp.TryGetOtherPK(data, Rc, KeyPbkdf2, out byte[] PK))
                    {
                        return AuthCode.ServerNotAuthenticated;
                    }
                    SK = CryptHelp.GetSharedSecret(DH, PK);
                    
                    SendDeviceApp(tcpClient, SK);
                    // get session id
                    data = Receive(tcpClient, buffer);
                    sessionId = CryptHelp.DecryptAesToInt(data, SK);
                }
                catch (CryptographicException)
                {
                    authCode = AuthCode.ServerWrongData;
                }
                catch (ArgumentOutOfRangeException) 
                {
                    authCode = AuthCode.ServerWrongData;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                /*finally 
                {
                    if (tcpClient != null  && tcpClient.Connected)
                    {
                        tcpClient?.Disconnect(false);
                    }
                }*/
            }
            return authCode;
        }
        byte[] SendLogin(Socket tcpClient, string login, byte[] HSP)
        {
            byte[] loginBytes = DataHelp.GetBytes(login);
            CryptHelp.GetRandomBytes(out byte[] Rc);
            // временная метка (UTC)
            byte[] toEncrypt = AddTimestamp(Rc);
            byte[] encrypt = CryptHelp.EncryptAes(toEncrypt, HSP);

            byte[] toSend = new byte[encrypt.Length + loginBytes.Length + 1];
            toSend[0] = (byte)loginBytes.Length;
            Array.Copy(loginBytes, 0, toSend, 1, loginBytes.Length);
            Array.Copy(encrypt, 0, toSend, loginBytes.Length + 1, encrypt.Length);

            AddAuthCode(ref toSend, AuthCode.Login);
            tcpClient.Send(toSend);
            return Rc;
        }
        byte[] AddTimestamp(byte[] data)
        {
           return DataHelp.CombineArrays(DateHelp.GetUtcBytes(DateTime.Now), data);
        }
        void GetRsParams(byte[] Rs, out byte[] salt, out int iterations)
        {
            salt = new byte[CryptHelp.RByteSize];
            Array.Copy(Rs, salt, salt.Length);
            byte[] i = new byte[Rs.Length - CryptHelp.RByteSize];
            Array.Copy(Rs, salt.Length, i, 0, i.Length);
            iterations = BitConverter.ToInt32(i, 0);
            if (iterations < CryptHelp.IterationsMin)
            {
                throw new ArgumentOutOfRangeException(nameof(iterations));
            }
        }
        void SendDeviceApp(Socket tcpClient, byte[] SK)
        {
            byte[] toSend = CryptHelp.EncryptAes(Device, SK);
            tcpClient.Send(toSend);
        }
        public AuthCode Request(int sessionId, byte[] SK, byte[] data, out byte[] responce, SetProgress setProgress = null,  int receiveTimeout = 360_000)
        {
            AuthCode authCode;
            responce = null;
            using (var tcpClient = getSocket())
            {
                tcpClient.ReceiveTimeout = receiveTimeout;
                try
                {
                    tcpClient.Connect(ServerSettings.Host, ServerSettings.Port);
                    byte[] buffer = new byte[bufferSize];
                    SendRequestCode(tcpClient, sessionId, SK);

                    byte[] answer = Receive(tcpClient, buffer);
                    GetAuthCode(ref answer, out authCode);
                    
                    if (authCode != AuthCode.Success)
                    {
                        // сессия не найдена или ключ просрочен
                        return authCode;
                    }
                    byte[] Rs = CryptHelp.DecryptAesToBytes(answer, SK);
                    SendData(tcpClient,SK, data, Rs, setProgress);
                    ReceiveCode code = ReceiveData(tcpClient, out responce, buffer, SK, setProgress);
                    // данные неверные, повреждены и/или неверный hmac пакета 
                    if (code != ReceiveCode.Received)
                    {
                        return AuthCode.ServerWrongData;
                    }
                }
                catch (CryptographicException)
                {
                    authCode = AuthCode.ServerWrongData;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    tcpClient?.Disconnect(false);
                }
            }
            return authCode;
        }
        public AuthCode ChangeSessionKey(int sessionId, ref byte[] SK)
        {
            AuthCode authCode;
            using (var tcpClient = getSocket())
            {
                tcpClient.Connect(ServerSettings.Host, ServerSettings.Port);
                CryptHelp.GetRandomBytes(out byte[] Rc);
                SendChangeCode(tcpClient, sessionId, Rc, SK);
                byte[] buffer = new byte[bufferSize];
                byte[] encrypt = Receive(tcpClient, buffer);
                if (!CryptHelp.CheckDecryptPackage(encrypt, SK, out byte[] decrypt, Rc))
                {
                    return AuthCode.ServerNotAuthenticated;
                }
                SplitChangeRequest(decrypt, out byte[] serverPK, out byte[] Rs);
                ECDiffieHellmanCng DH = CryptHelp.GetDH();
                byte[] PK = DH.PublicKey.ToByteArray();
                tcpClient.Send(CryptHelp.EncryptPackage(PK, SK, Rs));
                byte[] request = Receive(tcpClient, buffer);
                GetAuthCode(ref request, out authCode);
                if (authCode == AuthCode.Success)
                {
                    SK = CryptHelp.GetSharedSecret(DH, serverPK);
                }
            }
            return authCode;
        }

        void SendRequestCode(Socket tcpClient, int sessionId, byte[] SK)
        {
            // code\session id\TS
            byte[] timestamp = CryptHelp.EncryptAes(DateHelp.GetUtcBytes(DateTime.Now), SK);
            byte[] toSend = DataHelp.CombineArrays(BitConverter.GetBytes(sessionId), timestamp);
            AddAuthCode(ref toSend, AuthCode.Request);
            tcpClient.Send(toSend);
        }
        void SendChangeCode(Socket tcpClient, int sessionId, byte[] Rc, byte[] SK)
        {
            byte[] date = DateHelp.GetUtcBytes(DateTime.Now);
            //id,Rc,TS
            byte[] toEncrypt = AddTimestamp(Rc);
            byte[] toSend = DataHelp.CombineArrays(BitConverter.GetBytes(sessionId), CryptHelp.EncryptAes(toEncrypt, SK));
            AddAuthCode(ref toSend, AuthCode.ChangeSessionKey);
            tcpClient.Send(toSend);
        }
    }
}
