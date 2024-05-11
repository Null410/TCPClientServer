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
            byte[] xmlBytes = Encoding.UTF8.GetBytes(xmlString);
            using (DataSet ds = new DataSet())
            using (MemoryStream ms = new MemoryStream(xmlBytes))
            {
                ds.ReadXml(ms);
                return ds.Tables[0];
            }
        }
    }
    public enum QueryCode
    {
        SessionList,
        DeleteSession,
        FilesList,
        SendFile,
        GetFile,
        DeleteFile
    }
}
