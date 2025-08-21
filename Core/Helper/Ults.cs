using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Core.Helper
{
    public static class Ults
    {
        public  const int SIZE_SALTS = 5;
        public const int IsNotDeleted =0; 
        public const int Deleted =0; 
      
        public static string CreateSalt(int size)
        {
        //Generate a cryptographic random number.
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            byte[] buff = new byte[size];
            rng.GetBytes(buff);
            return Convert.ToBase64String(buff);
        }
        public static string EscapeTags(string s)
        {
            s = Regex.Replace(System.Web.HttpUtility.HtmlDecode(s), @"<[^>]*>", " ");
            s = Regex.Replace(s, @"\s{2,}", " ", RegexOptions.IgnoreCase);
            return s.Replace("  ", " ").Trim();
        }
        public static string EscapeScript(string s)
        {
            return Regex.Replace(System.Web.HttpUtility.HtmlDecode(s), @"<script[\s\S]+</script *>", string.Empty, RegexOptions.IgnoreCase);
        }

        public static string GetDescription(System.Enum enumType)
        {
            if (enumType == null) return string.Empty;

            FieldInfo fi = enumType.GetType().GetField(enumType.ToString());
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attributes.Length > 0)
            {
                return attributes[0].Description;
            }
            else
            {
                return enumType.ToString();
            }
        }
    }
}
