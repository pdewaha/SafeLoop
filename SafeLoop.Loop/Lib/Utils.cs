using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public static class Utils
    {
        public static double? limitDecimal(double? pData, int pPrecision = 4)
        {
            return pData.HasValue ? Math.Round(pData.Value, pPrecision) : (double?)null;
        }

        public static double? Round(this double? pValue, int pDecimals = 3)
        {         
            return pValue.HasValue ? Math.Round(pValue.Value, pDecimals) : (double?)null;
        }

        public static bool AreEquals(this double[] pData)
        {

            for (var i = 1; i < pData.Length; i++)
                if (pData[i] != pData[i - 1])
                    return false;

            return true;
        }


        public static T?[] surrounding<T>(this T?[] array, int offset, int length) where T : struct
        {
            var result = new T?[length];

            var sideLen = (int)Math.Round(length / 2d);

            for (int i =-sideLen, j=0; i <= sideLen; i++,j++)
                result[j] = array[offset+i];

            return result;
        }



        public static long generateTimeIndex(DateTimeOffset pTS)
        {
            return (long)Math.Round(pTS.Subtract(new DateTimeOffset(2020, 1, 1, 0, 0, 0, new TimeSpan())).TotalSeconds / 300d);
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
    }
}
