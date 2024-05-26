using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public static class CryptHelp
    {
        static readonly CipherMode aesMode = CipherMode.CBC;
        const PaddingMode paddingMode = PaddingMode.;
        static readonly int aesBlockSize = 128;
        static readonly int aesByteBlockSize = aesBlockSize / 8;
        static readonly int aesKeySize = 256;
        internal static readonly int AesByteKeySize = aesKeySize / 8;
        internal static readonly int RByteSize = AesByteKeySize;
        internal static readonly int IterationsMin = 10_000;
        static readonly int IterationsMax = 100_000;
        static readonly int publicKeyByteSize = 72;
        internal static void GetRandomBytes(out byte[] bytes)
        {
            GetRandomBytes(out bytes, RByteSize);
        }
        internal static void GetRandomBytes(out byte[] bytes, int len)
        {
            bytes = new byte[len];
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                rngCsp.GetBytes(bytes);
            }
        }
        internal static int GetRandIterations()
        {
            Random rnd = new Random();
            return rnd.Next(IterationsMin, IterationsMax + 1);
        }
        
        internal static byte[] ComputeHash(byte[] value)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(value);
            }
        }
        internal static byte[] ComputeHash(string value)
        {
            return ComputeHash(DataHelp.GetBytes(value));
        }

        internal static bool CompareWithHash(byte[] hash, byte[] value)
        {
            return hash.SequenceEqual(ComputeHash(value));
        }
        internal static bool CompareWithHash(byte[] hash, string value)
        {
            return CompareWithHash(hash, DataHelp.GetBytes(value));
        }
        public static byte[] GetHSP(string login, string password)
        {
            return ComputeHash(password + login);
        }
        internal static byte[] ComputeHMAC(byte[] value, byte[] key)
        {
            using (var hmac = new HMACSHA256(key))
            {
                return hmac.ComputeHash(value);
            }
        }
        static Aes getAes(byte[] key, byte[] IV, PaddingMode padding = paddingMode)
        {
            Aes aes = getAes(key, padding);
            aes.IV = IV;
            return aes;
        }
        static Aes getAes(byte[] key, PaddingMode padding = paddingMode)
        {
            Aes aes = Aes.Create();
            aes.BlockSize = aesBlockSize;
            aes.KeySize = aesKeySize;
            aes.Key = key;
            aes.Mode = aesMode;
            aes.Padding = padding;
            return aes;
        }
        internal static byte[] EncryptAes(string value, byte[] key)
        {
            using (Aes aes = getAes(key))
            {
                byte[] IV = aes.IV;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, IV);
                using (var ms = new MemoryStream())
                {
                    ms.Write(IV, 0, IV.Length);
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(value);
                        }
                    }
                    return ms.ToArray();
                }
            }
        }
        internal static byte[] EncryptAes(byte[] value, byte[] key)
        {
            return EncryptAes(DataHelp.GetString(value), key);
        }
        internal static byte[] EncryptAesNonePaddig(byte[] value, byte[] key)
        {
            int len = getNonePaddingLen(value.Length);
            GetRandomBytes(out byte[] tmp, len - value.Length);
            using (Aes aes = getAes(key, PaddingMode.None))
            {
                byte[] IV = aes.IV;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, IV);
                using (var ms = new MemoryStream())
                {
                    ms.Write(IV, 0, IV.Length);
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs, DataHelp.DataEncoding))
                        {
                            sw.Write(DataHelp.GetString(DataHelp.CombineArrays(value, tmp)));
                        }
                    }
                    return ms.ToArray();
                }
            }
        }
        internal static byte[] DecryptAesNonePadding(byte[] bytes, byte[] key)
        {
            splitIV(bytes, out byte[] IV, out byte[] value);
            using (Aes aes = getAes(key, IV, PaddingMode.None))
            {
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream(value))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(cs, DataHelp.DataEncoding))
                        {
                            return DataHelp.GetBytes(sr.ReadToEnd());
                        }
                    }
                }
            }
        }
        internal static int getNonePaddingLen(int bytesLen)
        {
            int len = bytesLen + aesByteBlockSize - 1;
            len -= (len % aesByteBlockSize );
            return len;
        }
        internal static byte[] EncryptAes(int value, byte[] key)
        {
            return EncryptAes(BitConverter.GetBytes(value), key);
        }

        static string DecryptAes(byte[] value, byte[] key, byte[] IV)
        {
            using (Aes aes = getAes(key, IV))
            {
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream(value))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        internal static string DecryptAes(byte[] bytes, byte[] key)
        {
            splitIV(bytes, out byte[] IV, out byte[] value);
            return DecryptAes(value, key, IV);
        }
        static void splitIV(byte[] bytes, out byte[] IV, out byte[] value)
        {
            IV = new byte[aesByteBlockSize];
            value = new byte[bytes.Length - IV.Length];
            Array.Copy(bytes, IV, IV.Length);
            Array.Copy(bytes, IV.Length, value, 0, value.Length);
        }
        internal static byte[] DecryptAesToBytes(byte[] bytes, byte[] key)
        {
            return DataHelp.GetBytes(DecryptAes(bytes, key));
        }
        internal static int DecryptAesToInt(byte[] bytes, byte[] key)
        {
            return BitConverter.ToInt32(DataHelp.GetBytes(DecryptAes(bytes, key)), 0);
        }
        internal static byte[] GetKeyPbkdf2(byte[] password, byte[] salt, int iterations)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(AesByteKeySize);
            }
        }
        internal static bool TryGetOtherPK(byte[] date, byte[] R, byte[] KeyPbkdf2, out byte[] PK)
        {
            PK = new byte[CryptHelp.publicKeyByteSize];
            Array.Copy(date, PK, PK.Length);
            
            byte[] toHmac = DataHelp.CombineArrays(PK, R);
            // ожидаемый hmac
            var expectedHmac = CryptHelp.ComputeHMAC(toHmac, KeyPbkdf2);
            // что прислал
            byte[] sHmac = new byte[expectedHmac.Length];
            Array.Copy(date, PK.Length, sHmac, 0, sHmac.Length);
            return expectedHmac.SequenceEqual(sHmac);
        }
        internal static ECDiffieHellmanCng GetDH()
        {
            return new ECDiffieHellmanCng(aesKeySize)
            {
                KeyDerivationFunction = ECDiffieHellmanKeyDerivationFunction.Hash,
                HashAlgorithm = CngAlgorithm.Sha256
            };
        }
        internal static byte[] GetSharedSecret(ECDiffieHellmanCng DH, byte[] publicKey)
        {
            return DH.DeriveKeyMaterial(CngKey.Import(publicKey, CngKeyBlobFormat.EccPublicBlob));
        }

        public static byte[] EncryptPackage(byte[] data, byte[] SK, byte[] Rs = null)
        {
            byte[] hash = ComputeHash(Rs != null ? DataHelp.CombineArrays(data, Rs) : data);
            return EncryptAes(DataHelp.CombineArrays(hash, data), SK);
        }
        public static byte[] EncryptPackage(byte[] data, byte[] SK, int allDataSize, byte[] Rs = null)
        {
            byte[] size = BitConverter.GetBytes(allDataSize);
            return EncryptPackage(DataHelp.CombineArrays(size, data), SK, Rs);
        }
        public static bool CheckDecryptPackage(byte[] packageData, byte[] SK,
            out byte[] data, byte[] Rs = null)
        {
            byte[] decrypt = DecryptAesToBytes(packageData, SK);
            // hash\data
            byte[] hash = new byte[AesByteKeySize];
            Array.Copy(decrypt, hash, hash.Length);
            data = new byte[decrypt.Length - hash.Length];
            Array.Copy(decrypt, hash.Length, data, 0, data.Length);
            return CompareWithHash(hash, Rs != null ? DataHelp.CombineArrays(data, Rs) : data);
        }
    }
}
