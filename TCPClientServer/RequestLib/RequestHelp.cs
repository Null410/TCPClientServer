using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestLib
{
    public static class RequestHelp
    {
        const int codeBytesSize = sizeof(int);
        public const int MaxReceiveMByteSize = 256;
        public const int MaxReceiveByteSize = MaxReceiveMByteSize * 1024 * 1024;
        public static byte[] AddCode(byte[] value, QueryCode code)
        {
            return GetBytesCode(code).Concat(value).ToArray();
        }
        public static byte[] GetBytesCode(QueryCode code)
        {
            return BitConverter.GetBytes((int)code);
        }
        public static QueryCode GetCodeFromRequestBytes(byte[] bytes, out byte[] value)
        {
            value = bytes.Skip(codeBytesSize).ToArray();
            return (QueryCode)BitConverter.ToInt32(bytes, 0);
        }
        public static string DataTableToXMLString(DataTable dataTable)
        {
            return dataTable.DataSet.GetXml();
        }
        public static DataTable DataTableFromXMLString(string xmlString)
        {
            if (xmlString == null || xmlString.Length == 0)
            {
                return null;
            }
            byte[] xmlBytes = Encoding.UTF8.GetBytes(xmlString);
            using (DataSet ds = new DataSet())
            using (MemoryStream ms = new MemoryStream(xmlBytes))
            {
                ds.ReadXml(ms);
                if (ds.Tables.Count > 0)
                {
                    return ds.Tables[0];
                }
                return null;
            }
        }
        public static byte [] FileToRequestData(byte[] bytes, byte[] fileName)
        {
            byte[] nameBytesSize = BitConverter.GetBytes(fileName.Length);
            return nameBytesSize.Concat(fileName).Concat(bytes).ToArray();
        }
        public static void FileFromRequestData(byte[] request, out byte[] fileName, out byte[] bytes)
        {
            int nameBytesSize = BitConverter.ToInt32(request, 0);
            fileName = new byte[nameBytesSize];
            Array.Copy(request, codeBytesSize, fileName, 0, fileName.Length);
            bytes = new byte[request.Length - fileName.Length - codeBytesSize];
            Array.Copy(request, fileName.Length + codeBytesSize, bytes, 0, bytes.Length);
        }
    }
    public enum QueryCode
    {
        SessionList,
        DeleteSession,
        FilesList,
        SendFile,
        GetFile,
        DeleteFile,
        DeleteOtherSessions
    }
}
