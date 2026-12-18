using System.Text.RegularExpressions;
using UnityEngine;

namespace JoeyDebugging
{
    public static class Debugger
    {
        /// <summary>
        /// Logs the message with a script name indicator.
        /// </summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="typeNameHighlight">Color to highlight the script name in hexadecimal format.</param>
        /// <typeparam name="T">The script that is logging the message.</typeparam>
        public static void Log<T>(string msg, string typeNameHighlight = "#FFFFFF")
        {
            typeNameHighlight = FormatHexidecimalCode(typeNameHighlight);
            if (typeNameHighlight == "") return;
            
            Debug.Log($"<color={typeNameHighlight}>[{typeof(T)}]</color> {msg}");
        }
        
        /// <summary>
        /// Logs the message with a script name indicator.
        /// </summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="typeNameHighlight">Color to highlight the script name in hexadecimal format.</param>
        /// <typeparam name="T">The script that is logging the message.</typeparam>
        public static void LogWarning<T>(string msg, string typeNameHighlight = "#FFFFFF")
        {
            typeNameHighlight = FormatHexidecimalCode(typeNameHighlight);
            if (typeNameHighlight == "") return;

            Debug.LogWarning($"<color={typeNameHighlight}>[{typeof(T)}]</color> {msg}");
        }
        
        /// <summary>
        /// Logs the message with a script name indicator.
        /// </summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="typeNameHighlight">Color to highlight the script name in hexadecimal format.</param>
        /// <typeparam name="T">The script that is logging the message.</typeparam>
        public static void LogError<T>(string msg, string typeNameHighlight = "#FFFFFF")
        {
            typeNameHighlight = FormatHexidecimalCode(typeNameHighlight);
            if (typeNameHighlight == "") return;

            Debug.LogError($"<color={typeNameHighlight}>[{typeof(T)}]</color> {msg}");
        }

        private static string FormatHexidecimalCode(string colorCode)
        {
            colorCode = colorCode.StartsWith("#") ? colorCode : "#" + colorCode;
            
            if (!Regex.IsMatch(colorCode, @"^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{3})$"))
            {
                Debug.LogError("Invalid HTML color code!");
                return "";
            }
            
            return colorCode;
        }
    }
}
