using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProtocolLib
{
    public static class DataHelp
    {
        public static readonly Encoding DataEncoding = Encoding.GetEncoding("windows-1251");
        public static byte[] GetBytes(string str)
        {
            return DataEncoding.GetBytes(str);
        }
        public static string GetString(byte[] bytes)
        {
            return DataEncoding.GetString(bytes);
        }
        public static byte[] CombineArrays(byte[] first, byte[] second)
        {
            byte[] res = new byte[first.Length + second.Length];
            Array.Copy(first, res, first.Length);
            Array.Copy(second, 0, res, first.Length, second.Length);
            return res;
        }
        public static byte[] AddDataSize(byte[] data)
        {
            return DataHelp.CombineArrays(BitConverter.GetBytes((Int32)data.Length), data);
        }
        public static int SplitDataSize(ref byte[] data)
        {
            int intSize = sizeof(Int32);
            byte[] tmp = new byte[data.Length - intSize];
            Array.Copy(data, intSize, tmp, 0, tmp.Length);
            
            intSize = BitConverter.ToInt32(data, 0);
            data = tmp;
            return intSize;
        }
        public static int SplitSessionId(ref byte[] data)
        {
            return SplitDataSize(ref data);
        }
        public static void SerializeToFile(Object obj, string filePath)
        {
            byte[] data = GetBytes(JsonSerializer.Serialize(obj));
            File.WriteAllBytes(filePath, data);
        }
        public static T DeserializeFromFile<T>(string filePath)
        {
            string json = GetString(File.ReadAllBytes(filePath));
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
