using System;
using System.Collections.Generic;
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
        public string App { get; private set; }
        public ClientHelp(string host, int port, string device, string app,
            int receiveTimeout = 15000): base(host, port, receiveTimeout)
        {
            Device = device;
            App = app;
        }
        public AuthCode TryLogin(string login, string password, out byte[] SK, out int sessionId)
        {
            AuthCode authCode;
            SK = null;
            sessionId = -1;
            using (var tcpClient = getSocket())
            {
                try
                {
                    tcpClient.Connect(Host, Port);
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
                finally 
                {
                    tcpClient?.Disconnect(false); 
                }
            }
            return authCode;
        }
        byte[] SendLogin(Socket tcpClient, string login, byte[] HSP)
        {
            byte[] loginBytes = CryptHelp.GetBytes(login);
            CryptHelp.GetRandomBytes(out byte[] Rc);
            // временная метка (UTC)
            byte[] timeTicks = DateHelp.GetUtcBytes(DateTime.Now);
            byte[] toEncrypt = CryptHelp.CombineArrays(Rc, timeTicks);
            byte[] encrypt = CryptHelp.EncryptAes(toEncrypt, HSP);

            byte[] toSend = new byte[encrypt.Length + loginBytes.Length + 1];
            toSend[0] = (byte)loginBytes.Length;
            Array.Copy(loginBytes, 0, toSend, 1, loginBytes.Length);
            Array.Copy(encrypt, 0, toSend, loginBytes.Length + 1, encrypt.Length);

            AddAuthCode(ref toSend, AuthCode.Login);
            tcpClient.Send(toSend);
            return Rc;
        }
        void GetRsParams(byte[] Rs, out byte[] salt, out int iterations)
        {
            salt = new byte[CryptHelp.AesByteKeySize];
            Array.Copy(Rs, salt, salt.Length);
            byte[] i = new byte[Rs.Length - CryptHelp.AesByteKeySize];
            Array.Copy(Rs, salt.Length, i, 0, i.Length);
            iterations = BitConverter.ToInt32(i, 0);
            if (iterations < CryptHelp.IterationsMin)
            {
                throw new ArgumentOutOfRangeException(nameof(iterations));
            }
        }
       
        void SendDeviceApp(Socket tcpClient, byte[] SK)
        {
            string tmp = Device + split + App;
            byte[] toSend = CryptHelp.EncryptAes(tmp, SK);
            tcpClient.Send(toSend);
        }
    }
}
