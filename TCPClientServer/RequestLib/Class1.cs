using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestLib
{
    public static class RequestHelp
    {
        const int codeBytesSize = 4;
        public static byte[] AddCode(byte[] value, QueryCode code)
        {
            return GetCode(code).Concat(value).ToArray();
        }
        public static byte[] GetCode(QueryCode code)
        {
            return BitConverter.GetBytes((int)code);
        }
        public static QueryCode GetCodeFromBytes(byte[] bytes, out byte[] value)
        {
            value = bytes.Skip(codeBytesSize).ToArray();
            return (QueryCode)BitConverter.ToInt32(bytes, 0);
        }
        public static string DataTableToString(DataTable dataTable)
        {
            StringBuilder stringBuilder = new StringBuilder();
            
            return stringBuilder.ToString();
        }
    }
    public enum QueryCode
    {
        AuthList
    }
}
