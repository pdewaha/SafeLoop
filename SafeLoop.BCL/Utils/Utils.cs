using Newtonsoft.Json;
using RestSharp;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SafeLoop.BCL
{
    public static class Utils
    {
        public const string TAG = "Utils";

        public static List<T> ToEntities<T>(this ICloudQuerySnapshot docs) where T : class
        {
            var result = new List<T>();

            foreach (var item in docs.Documents)
            {
                var tmp = item.ToObject<T>();

                if (tmp is CloudEntity)
                    (tmp as CloudEntity).setID(item.Id);

                result.Add(tmp);
            }

            return result;
        }

        public static T First<T>(this ICloudQuerySnapshot docs) where T : class
        {
            var result = docs.ToEntities<T>();
            return (result.Count > 0) ? result[0] : null;
        }

        public static bool haveWorkingNSConfigured()
        {
            var settings = CloudSettings.get<CloudSettings>();
            return settings != null && settings.nightscoutWorking;
        }

        public static object instanciateByString(string pClass)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var type = assembly.GetTypes().First(t => t.Name == pClass);
            return Activator.CreateInstance(type);
        }

        public static string getConstant(this Type pType, bool pInherit, string pName)
        {
            var field = pType.GetField(pName, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            return field?.GetValue(null)?.ToString();
        }

        public static string getTag(this Type pType)
        {
            return pType.getConstant(false, "TAG") ?? pType.Name;
        }

        public static string getDocument(this Type pType)
        {
            return pType.getConstant(false, "DOCUMENT");
        }

        public static string toSHA256(this string pSource)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pSource));
                var sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool isNumeric(this string s)
        {
            return double.TryParse(s, out _);
        }

        public static string toUnicode(this string pSource)
        {
            return Regex.Replace(pSource, @"[^\u0000-\u007F]", c =>
                string.Format(@"\u{0:x4}", (int)c.Value[0]));
        }

        public static T clamp<T>(this T val, T min, T max) where T : IComparable<T>
        {
            if (val.CompareTo(min) < 0) return min;
            if (val.CompareTo(max) > 0) return max;
            return val;
        }
    }
}