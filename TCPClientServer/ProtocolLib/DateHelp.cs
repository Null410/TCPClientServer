using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtocolLib
{
    //internal
    public static class DateHelp
    {
        readonly static double epsSeconds = new TimeSpan(0, 1, 0).TotalSeconds;
        public readonly static int DateByteSize = sizeof(long);
        /*readonly static string dateFormat = "yyyyMMddHHmmss";
        public readonly static int dateSize = dateFormat.Length;*/
        public static bool CompareTime(DateTime utcDate, DateTime currentDate, bool isCurrentUtc = false)
        {
            return CompareTime(utcDate, currentDate, epsSeconds, isCurrentUtc);
        }
        public static bool CompareTime(DateTime utcDate, DateTime currentDate, double epsSeconds, bool isCurrentUtc = false)
        {
            if (!isCurrentUtc)
            {
                currentDate = GetUniversalDateTime(currentDate);
            }
            return Math.Abs(currentDate.Subtract(utcDate).TotalSeconds) <= epsSeconds;
        }
        public static DateTime GetUniversalDateTime(DateTime date)
        {
            return TimeZone.CurrentTimeZone.ToUniversalTime(date);
        }
        /// <summary>
        /// Приводит дату к UTC и конвертирует в массив байт
        /// </summary>
        /// <param name="date">Дата</param>
        /// <returns></returns>
        public static byte[] GetUtcBytes(DateTime date)
        {
            return BitConverter.GetBytes(GetUniversalDateTime(date).Ticks);
        }
        /// <summary>
        /// Получает дату UTC из массива байт 
        /// </summary>
        /// <param name="bytes">Массив байт даты UTC</param>
        /// <param name="date">Дата</param>
        /// <returns></returns>
        public static bool TryGetDateFromBytes(byte[] bytes, out DateTime date)
        {
            try
            {
                date = new DateTime(BitConverter.ToInt64(bytes,0), DateTimeKind.Utc);
            }
            catch (Exception)
            {
                date = DateTime.MinValue;
                return false;
            }
            return true;
        }
        public static string GetStrFromDate(DateTime date, string dateFormat)
        {
            return date.ToString(dateFormat);
        }
        public static bool TryGetDateFromStr(string value, string dateFormat, out DateTime date)
        {
            try
            {
                date = DateTime.ParseExact(value, dateFormat, null);
            }
            catch(Exception)
            {
                date = DateTime.MinValue;
                return false;
            }
            return true;
        }
    }
}
