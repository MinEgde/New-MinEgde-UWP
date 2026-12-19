using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>Minecraft 文本处理和输入校验。</summary>
    internal static class MinecraftText
    {
        private static readonly Regex FormatCodes = new Regex("\u00A7.");
        private static readonly Regex AnsiCodes = new Regex("\u001B\\[[0-9;]*m");
        private static readonly Regex PlayerName = new Regex("^[A-Za-z0-9_]{1,16}$");
        private static readonly Regex ListLine = new Regex(
            @"There are (\d+)(?: of a max(?:imum)? of |/)(\d+) players online:?\s*(.*)",
            RegexOptions.Singleline | RegexOptions.IgnoreCase);

        /// <summary>去掉 § 颜色代码和 ANSI 颜色代码。</summary>
        public static string StripFormatting(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            return AnsiCodes.Replace(FormatCodes.Replace(text, string.Empty), string.Empty).Trim();
        }

        /// <summary>Java 版玩家名：1–16 位字母、数字、下划线。用来防止把额外内容拼进命令里。</summary>
        public static bool IsValidPlayerName(string name)
        {
            return name != null && PlayerName.IsMatch(name);
        }

        /// <summary>把换行和制表符变成空格，去掉其他控制字符，并限制长度。</summary>
        public static string CleanText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (c == '\r' || c == '\n' || c == '\t')
                {
                    sb.Append(' ');
                }
                else if (!char.IsControl(c))
                {
                    sb.Append(c);
                }
            }

            string cleaned = sb.ToString().Trim();
            return cleaned.Length > maxLength ? cleaned.Substring(0, maxLength) : cleaned;
        }

        /// <summary>解析 list 命令的输出，例如 "There are 2 of a max of 20 players online: a, b"。</summary>
        public static bool TryParsePlayerList(string output, out int online, out int max, out List<string> players)
        {
            online = 0;
            max = 0;
            players = new List<string>();

            if (string.IsNullOrEmpty(output))
            {
                return false;
            }

            Match match = ListLine.Match(StripFormatting(output));
            if (!match.Success)
            {
                return false;
            }

            int.TryParse(match.Groups[1].Value, out online);
            int.TryParse(match.Groups[2].Value, out max);

            string[] parts = match.Groups[3].Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                string name = part.Trim();
                if (name.Length > 0)
                {
                    players.Add(name);
                }
            }

            return true;
        }
    }
}
