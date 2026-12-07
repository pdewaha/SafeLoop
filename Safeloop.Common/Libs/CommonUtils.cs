using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SafeLoop.Common
{
    public static class CommonUtils
    {
        public const string TAG = "Utils";

            public static void ShiftLeft<T>(this List<T> lst, int shifts)
        {
            for (int i = shifts; i < lst.Count; i++)
            {
                lst[i - shifts] = lst[i];
            }

            for (int i = lst.Count - shifts; i < lst.Count; i++)
            {
                lst[i] = default(T);
            }
        }

        public static bool AreEquals(this double[] pData)
        {

            for (var i = 1; i < pData.Length; i++)
                if (pData[i] != pData[i - 1])
                    return false;

            return true;
        }
     

        public static void Fill(this double[] pData, double pDouble)
        {
            for (var i = 0; i < pData.Length; i++)
                pData[i] = pDouble;
        }

        /// <summary>
        /// Parse user input to double, accepting both comma and dot as decimal separator
        /// </summary>
        public static bool TryParseDouble(string input, out double result)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                result = 0;
                return false;
            }

            // Normalize: replace comma with dot for invariant parsing
            string normalized = input.Trim().Replace(',', '.');

            // Parse using invariant culture (always uses dot)
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        /// <summary>
        /// Format double for display using current culture (respects user's locale)
        /// </summary>
        public static string FormatDouble(double value, string format = "#######0.##")
        {
            return value.ToString(format, CultureInfo.CurrentCulture);
        }

        public static string Text(this double pData)
        {
            // Display using current culture (German users see "3,5")
            return FormatDouble(pData);
        }
      

        public static string Ending(this string pData, int pLength)
        {
            return (pData.Length > pLength) ? pData.Substring(pData.Length-pLength, pLength) : pData;
        }

        public static string SkipEnding(this string pData, int pLength)
        {
            return pData.Substring(0, pData.Length-Math.Min(pData.Length, pLength));
        }

        public static string Text(this double? pData, string pDefault="-")
        {
            return pData.HasValue ? Text(pData.Value) : pDefault;
        }

        public static void Zero(this double[] pData)
        {
            pData.Fill(0);
        }
        public static double[] ToDouble(this int[] pData)
        {
            return Array.ConvertAll(pData, x => (double)x);
        }

        public static double[] ToDouble(this long[] pData)
        {
            return Array.ConvertAll(pData, x => (double)x);
        }

        public static double[] ToDouble(this float[] pData)
        {
            return Array.ConvertAll(pData, x => (double)x);
        }


        public static float[] ToFloat(this double[] pData)
        {
            return Array.ConvertAll(pData, x => (float)x);
        }

        public static int[] ToInt(this double[] pData)
        {
            return Array.ConvertAll(pData, x => (int)Math.Round(x));
        }

        public static string filterPhonenumber(string pNumber)
        {
            if (pNumber == null)
                return null;

            return Regex.Replace(pNumber, "[^0-9]", "");
        }

        public static string getTag(this Type type, bool pFlatten=false)
        {

            return getConstant(type, pFlatten, "TAG");
        }

        public static string getConstant(this Type type, bool pFlatten, string pConstantName)
        {

            FieldInfo[] items = null;

            if (pFlatten)
                items = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            else
                items = type.GetFields(BindingFlags.Public | BindingFlags.Static/* | BindingFlags.FlattenHierarchy*/);

            if (items.Count<FieldInfo>() == 0 && pFlatten == false)
                return getTag(type, true);


            return items
                    .Where(fi => fi.IsLiteral && !fi.IsInitOnly && fi.FieldType == typeof(string) && fi.Name.Equals(pConstantName))
                    .Select(x => (string)x.GetRawConstantValue())
                    .ToList().FirstOrDefault();

        }


        public static long getTimeInDay(DateTime pDate)
        {
            return (long)pDate.TimeOfDay.TotalMinutes;
        }


        public static T copyObject<T>(T pSource, T pDestination)
        {

            var properties = pSource.GetType().GetProperties().Where(prop => prop.CanRead && prop.CanWrite);

            foreach (var prop in properties)
            {
                var baseValue = prop.GetValue(pDestination, null);
                var copyValue = prop.GetValue(pSource, null);

                //if (baseValue == null && copyValue != null)
                    prop.SetValue(pDestination, copyValue, null);
            }

            return pDestination;
        }
        /*
        public static T pasteFromDynamic<T>(dynamic pSource, T pDestination)
        {
            var destination = pDestination.GetType().GetProperties().Where(prop => prop.CanRead && prop.CanWrite);

            foreach (var prop in pSource.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                    //prop.Name
                    //prop.GetValue(pSource, null)); ;

                foreach (var dProp in destination)
                    if (dProp.Name == prop.Name)
                        dProp.SetValue(pDestination, prop.GetValue(pSource, null));
            }

            return pDestination;
        }
        */
        public static string ReadCString(this Encoding encoding, byte[] cString)
        {
            var nullIndex = Array.IndexOf(cString, (byte)0);
            nullIndex = (nullIndex == -1) ? cString.Length : nullIndex;
            return encoding.GetString(cString, 0, nullIndex);
        }

        public static string StripHTML(string htmlString)
        {

            string pattern = @"<(.|\n)*?>";

            return Regex.Replace(htmlString, pattern, string.Empty);
        }


        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string iBotEncoding<TKey, TValue>(this IDictionary<TKey, TValue> dictionary)
        {
            if (dictionary == null)
            {
                throw new ArgumentNullException("dictionary");
            }

            var items = from kvp in dictionary
                        select kvp.Key + "=" + kvp.Value;

            return string.Join(",", items);
        }


        public static TimeSpan? GetTimeGap(DateTime? pDate)
        {
            return pDate.HasValue ? DateTimeOffset.Now - pDate : null;
        }
        public static TimeSpan? MillisToAge(long? pMillis)
        {
            if (pMillis.HasValue == false)
            {
                return null;
            }

            return DateTimeOffset.Now - MillisToDate(pMillis);
        }

        public static DateTime? MillisToDate(long? pMillis)
        {
            if (pMillis.HasValue == false)
            {
                return null;
            }

            TimeSpan time = TimeSpan.FromMilliseconds(pMillis.Value);

            return (new DateTime(1970, 1, 1) + time).ToLocalTime();
        }



        public static Dictionary<string, string> Stringify(Dictionary<string, double> pIn)
        {
            var result = new Dictionary<string, string>();

            foreach (KeyValuePair<string, double> kvp in pIn)
            {
                result[kvp.Key] = kvp.Value.ToString();
            }

            return result;
        }

        public static string dateToPrettyAge(DateTimeOffset? pDatetime, bool pAllowSeconds = true, bool pRoundHighNumbers = true)
        {
            return TimeSpanToStringValue(DateTimeOffset.Now - pDatetime.Value, pAllowSeconds, pRoundHighNumbers);
        }

        public static string dateToPrettyAgeUnit(DateTimeOffset? pDatetime, bool pAbreviate = true, bool pAllowSeconds = true)
        {
            return TimeSpanToStringUnit(DateTimeOffset.Now - pDatetime.Value, pAbreviate, pAllowSeconds);
        }

        public static string SecondsToStringValue(long pSpan, bool pAllowSeconds = true, bool pRoundHighNumbers = true)
        {
            return TimeSpanToStringValue(new TimeSpan(0, 0, (int)pSpan), pAllowSeconds, pRoundHighNumbers);
        }

        public static string TimeSpanToLiteral(TimeSpan? pSpan, bool pAllowSeconds = true, bool pRoundHighNumbers = true) {
            
            return TimeSpanToStringValue(pSpan, pAllowSeconds, pRoundHighNumbers)+TimeSpanToStringUnit(pSpan, true, pAllowSeconds);
        }
            
        public static string TimeSpanToStringValue(TimeSpan? pSpan, bool pAllowSeconds = true, bool pRoundHighNumbers = true)
        {

            if (pSpan.HasValue == false)
            {
                return null;
            }

            if (pAllowSeconds && pSpan.Value.TotalSeconds < 60)
            {
                return string.Format("{0:0}", pSpan.Value.TotalSeconds);
            }

            if (pSpan.Value.TotalMinutes < 60)
            {
                return string.Format("{0:0}", Math.Max(pSpan.Value.TotalMinutes, 1));
            }

            if (pSpan.Value.TotalHours < 24)
            {
                return string.Format("{0:0.#}", pRoundHighNumbers && pSpan.Value.TotalHours > 2 ? Math.Round(pSpan.Value.TotalHours) : pSpan.Value.TotalHours);
            }

            return string.Format("{0:0.#}", pSpan.Value.TotalDays);
        }


        public static string SecondsToStringUnit(long pSpan, bool pAbreviate = true, bool pAllowSeconds = true)
        {
            return TimeSpanToStringUnit(new TimeSpan(0, 0, (int)pSpan), pAbreviate, pAllowSeconds);
        }

        public static string TimeSpanToStringUnit(TimeSpan? pSpan, bool pAbreviate = true, bool pAllowSeconds = true)
        {
            if (pSpan.HasValue == false)
            {
                return null;
            }

            if (pAllowSeconds && Math.Abs(pSpan.Value.TotalSeconds) < 60)
            {
                return pAbreviate ? "s" : "seconds";
            }

            if (Math.Abs(pSpan.Value.TotalMinutes) < 60)
            {
                return pAbreviate ? "m" : "minutes";
            }

            if (Math.Abs(pSpan.Value.TotalHours) < 24)
            {
                return pAbreviate ? "h" : "hours";
            }

            return pAbreviate ? "d" : "days";
        }
        public static string Hash(string input)
        {
            var hash = new SHA1Managed().ComputeHash(Encoding.UTF8.GetBytes(input));
            return string.Concat(hash.Select(b => b.ToString("x2")));
        }

        public static string getPrettyDateDelta(DateTimeOffset ts)
        {
            var delta = (DateTimeOffset.UtcNow - ts).TotalSeconds;

            if (delta < 60)
            {
                return delta.ToString("####0") + "s ago";
            }

            if (delta < 60 * 60)
            {
                return Math.Round(delta / 60d).ToString("####0") + "mins ago";
            }

            if (delta < 60 * 60 * 24)
            {
                return Math.Round(delta / 3600d).ToString("####0") + " hours ago";
            }

            return Math.Round(delta / 60 * 60 * 24d).ToString("####0") + " days ago";
        }


        public static double Text2IU(string pInput)
        {
            if (TryParseDouble(pInput, out double result) == false)
            {
                throw new Exception("No valid insulin dose given (" + pInput + ")");
            }

            return result;
        }

        public static int Text2Duration(string pInput)
        {
            if (pInput == null)
            {
                throw new Exception("Could not parse input to duration");
            }

            int result;
            if (int.TryParse(pInput, out result) == false)
            {
                throw new Exception("Could not parse input ()" + pInput + " to duration");
            }

            return result;
        }

        public static bool validateIU(string pInput, bool pAllowZeroValue = false)
        {
            if (pInput == null)
            {
                return false;
            }

            if (pInput.Length >= 2 && pInput[0] == '0' && pInput[1] != '.' && pInput[1] != ',')
            {
                return false;
            }

            Regex regex = new Regex(@"[0-9]+(\.[0-9]+){0,1}$"); //[0-9]+\.[0-9]+[%]{0,1} with percentage

            if (regex.Match(pInput).Success == false)
            {
                return false;
            }

            var result = 0.0d;
            if (Double.TryParse(pInput, out result) == false)
            {
                return false;
            }

            return result > 0 || pAllowZeroValue;
        }

        public static bool validatePositivNumber(string pInput, bool pAllowZeroValue = false)
        {

            if (pInput == null)
            {
                return false;
            }

            Regex regex = new Regex(@"[0-9]{2}$"); //[0-9]+\.[0-9]+[%]{0,1} with percentage
            return regex.Match(pInput).Success;

            if (regex.Match(pInput).Success == false)
            {
                return false;
            }

            int result;
            if (int.TryParse(pInput, out result) == false)
            {
                return false;
            }

            return result > 0 || pAllowZeroValue;
        }

        public static bool validateDuration(string pInput, bool pAllowZeroValue = false)
        {

            if (pInput == null)
            {
                return false;
            }

            Regex regex = new Regex(@"[0-9]{2}$"); //[0-9]+\.[0-9]+[%]{0,1} with percentage
            return regex.Match(pInput).Success;

            if (regex.Match(pInput).Success == false)
            {
                return false;
            }

            int result;
            if (int.TryParse(pInput, out result) == false)
            {
                return false;
            }

            return result > 0 || pAllowZeroValue;

        }


        public static bool validateInteger(string pInput, bool pAllowZeroValue = false)
        {

            if (pInput == null)
            {
                return false;
            }

            Regex regex = new Regex(@"[0-9]+$");
            return regex.Match(pInput).Success;

            if (regex.Match(pInput).Success == false)
            {
                return false;
            }

            int result;
            if (int.TryParse(pInput, out result) == false)
            {
                return false;
            }

            return result > 0 || pAllowZeroValue;

        }

        public static double parseIUString(string pInput)
        {
            double result;
            if (double.TryParse(pInput, out result) == false)
            {
                throw new Exception("No valid insulin dose given (" + pInput + ")");
            }

            return result;
        }


        public static double parseDurationString(string pInput)
        {
            if (int.TryParse(pInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) == false)
            {
                throw new Exception("No valid duration given (" + pInput + ")");
            }

            return result;
        }
    }
}