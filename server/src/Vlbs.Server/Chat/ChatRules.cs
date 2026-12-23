using System;
using System.Collections.Generic;
using System.Text;
using Vlbs.Protocol;

namespace Vlbs.Server.Chat
{
    public sealed class ChatValidation
    {
        public bool Ok { get; }
        public VlbsErrorCode Error { get; }
        public string Clean { get; }

        private ChatValidation(bool ok, VlbsErrorCode error, string clean)
        {
            Ok = ok;
            Error = error;
            Clean = clean;
        }

        public static ChatValidation Success(string clean)
        {
            return new ChatValidation(true, VlbsErrorCode.None, clean);
        }

        public static ChatValidation Fail(VlbsErrorCode error)
        {
            return new ChatValidation(false, error, string.Empty);
        }
    }

    public static class ChatRules
    {
        public const int GlobalMaxSymbols = 100;
        public const int GlobalMaxBytes = 400;
        public const int ClanMaxSymbols = 200;
        public const int ClanMaxBytes = 512;

        public static ChatValidation ValidateGlobal(string rawText, IReadOnlyList<string> badWords)
        {
            return Validate(rawText, badWords, GlobalMaxSymbols, GlobalMaxBytes);
        }

        public static ChatValidation ValidateClan(string rawText, IReadOnlyList<string> badWords)
        {
            return Validate(rawText, badWords, ClanMaxSymbols, ClanMaxBytes);
        }

        public static ChatValidation Validate(
            string rawText,
            IReadOnlyList<string> badWords,
            int maxSymbols,
            int maxBytes)
        {
            string normalized = Normalize(rawText);
            string withoutTags = StripTags(normalized);
            string clean = Censor(Normalize(withoutTags), badWords);
            if (clean.Length == 0)
            {
                return ChatValidation.Fail(VlbsErrorCode.InvalidText);
            }
            // Считаем UTF-16 единицы, как длина строки в C#/протоколе: 100 эмодзи не проходят лимит.
            if (clean.Length > maxSymbols || Encoding.UTF8.GetByteCount(clean) > maxBytes)
            {
                return ChatValidation.Fail(VlbsErrorCode.MessageTooLong);
            }
            return ChatValidation.Success(clean);
        }

        public static string Normalize(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            StringBuilder builder = new StringBuilder(text.Length);
            bool pendingSpace = false;
            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];
                bool isSpace = symbol <= '\u001F' || symbol == '\u007F' || char.IsControl(symbol)
                    || char.IsWhiteSpace(symbol);
                if (isSpace)
                {
                    if (builder.Length > 0)
                    {
                        pendingSpace = true;
                    }
                    continue;
                }
                if (pendingSpace)
                {
                    builder.Append(' ');
                    pendingSpace = false;
                }
                builder.Append(symbol);
            }
            return builder.ToString();
        }

        public static string StripTags(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            StringBuilder stripped = new StringBuilder(text.Length);
            int index = 0;
            while (index < text.Length)
            {
                int tagLength;
                if (text[index] == '[' && TryReadTagLength(text, index, out tagLength))
                {
                    index += tagLength;
                    continue;
                }
                stripped.Append(text[index]);
                index++;
            }
            StringBuilder plain = new StringBuilder(stripped.Length);
            for (int i = 0; i < stripped.Length; i++)
            {
                char symbol = stripped[i];
                if (symbol == '[' || symbol == ']' || symbol == '<' || symbol == '>')
                {
                    continue;
                }
                plain.Append(symbol);
            }
            return plain.ToString();
        }

        public static string Censor(string text, IReadOnlyList<string> badWords)
        {
            if (string.IsNullOrEmpty(text) || badWords == null || badWords.Count == 0)
            {
                return text ?? string.Empty;
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> ordered = new List<string>();
            for (int i = 0; i < badWords.Count; i++)
            {
                string word = badWords[i] == null ? null : badWords[i].Trim();
                if (!string.IsNullOrEmpty(word) && seen.Add(word))
                {
                    ordered.Add(word);
                }
            }
            ordered.Sort((first, second) =>
            {
                int byLength = second.Length.CompareTo(first.Length);
                return byLength != 0 ? byLength : string.CompareOrdinal(first, second);
            });
            char[] symbols = text.ToCharArray();
            for (int w = 0; w < ordered.Count; w++)
            {
                string word = ordered[w];
                int index = 0;
                while (index <= text.Length - word.Length)
                {
                    int found = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase);
                    if (found < 0)
                    {
                        break;
                    }
                    for (int k = found; k < found + word.Length; k++)
                    {
                        symbols[k] = '*';
                    }
                    index = found + word.Length;
                }
            }
            return new string(symbols);
        }

        private static bool TryReadTagLength(string text, int index, out int length)
        {
            length = 0;
            int rest = text.Length - index;
            if (rest < 3 || text[index] != '[')
            {
                return false;
            }
            if (text[index + 2] == ']')
            {
                char first = text[index + 1];
                if (first == '-' || first == 'b' || first == 'B' || first == 'i' || first == 'I'
                    || first == 'u' || first == 'U' || first == 's' || first == 'S'
                    || first == 'c' || first == 'C')
                {
                    length = 3;
                    return true;
                }
            }
            if (rest < 4)
            {
                return false;
            }
            if (text[index + 3] == ']')
            {
                if (text[index + 1] == '/' && IsSimpleTagLetter(text[index + 2]))
                {
                    length = 4;
                    return true;
                }
                if (IsHex(text[index + 1]) && IsHex(text[index + 2]))
                {
                    length = 4;
                    return true;
                }
            }
            if (rest >= 5 && text[index + 4] == ']'
                && (Matches(text, index, "[sub]") || Matches(text, index, "[sup]")))
            {
                length = 5;
                return true;
            }
            if (rest >= 6 && text[index + 5] == ']'
                && (Matches(text, index, "[/sub]") || Matches(text, index, "[/sup]")
                    || Matches(text, index, "[/url]")))
            {
                length = 6;
                return true;
            }
            if (rest >= 5 && Matches(text, index, "[url="))
            {
                int close = text.IndexOf(']', index + 4);
                length = close < 0 ? rest : close + 1 - index;
                return true;
            }
            if (rest >= 8 && text[index + 7] == ']' && AreHex(text, index + 1, 6))
            {
                length = 8;
                return true;
            }
            if (rest >= 10 && text[index + 9] == ']' && AreHex(text, index + 1, 8))
            {
                length = 10;
                return true;
            }
            return false;
        }

        private static bool IsSimpleTagLetter(char symbol)
        {
            return symbol == 'b' || symbol == 'B' || symbol == 'i' || symbol == 'I' || symbol == 'u'
                || symbol == 'U' || symbol == 's' || symbol == 'S' || symbol == 'c' || symbol == 'C';
        }

        private static bool Matches(string text, int index, string value)
        {
            if (index + value.Length > text.Length)
            {
                return false;
            }
            return string.Compare(text, index, value, 0, value.Length, StringComparison.OrdinalIgnoreCase) == 0;
        }

        private static bool IsHex(char symbol)
        {
            return (symbol >= '0' && symbol <= '9') || (symbol >= 'a' && symbol <= 'f')
                || (symbol >= 'A' && symbol <= 'F');
        }

        private static bool AreHex(string text, int start, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (!IsHex(text[start + i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
