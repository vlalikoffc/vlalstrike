using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public static class MapMiniJson
{
    public static object Parse(string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException("text");
        }
        int index = 0;
        object value = ParseValue(text, ref index);
        SkipWhitespace(text, ref index);
        if (index != text.Length)
        {
            throw new FormatException("JSON: лишние символы в позиции " + index);
        }
        return value;
    }

    private static object ParseValue(string text, ref int index)
    {
        SkipWhitespace(text, ref index);
        if (index >= text.Length)
        {
            throw new FormatException("JSON: неожиданный конец");
        }
        char c = text[index];
        switch (c)
        {
            case '{': return ParseObject(text, ref index);
            case '[': return ParseArray(text, ref index);
            case '"': return ParseString(text, ref index);
            case 't': Expect(text, ref index, "true"); return true;
            case 'f': Expect(text, ref index, "false"); return false;
            case 'n': Expect(text, ref index, "null"); return null;
            default: return ParseNumber(text, ref index);
        }
    }

    private static Dictionary<string, object> ParseObject(string text, ref int index)
    {
        Dictionary<string, object> result = new Dictionary<string, object>(StringComparer.Ordinal);
        index++;
        SkipWhitespace(text, ref index);
        if (index < text.Length && text[index] == '}')
        {
            index++;
            return result;
        }
        while (true)
        {
            SkipWhitespace(text, ref index);
            if (index >= text.Length || text[index] != '"')
            {
                throw new FormatException("JSON: ожидалось имя свойства в позиции " + index);
            }
            string name = ParseString(text, ref index);
            SkipWhitespace(text, ref index);
            if (index >= text.Length || text[index] != ':')
            {
                throw new FormatException("JSON: ожидалось ':' в позиции " + index);
            }
            index++;
            result[name] = ParseValue(text, ref index);
            SkipWhitespace(text, ref index);
            if (index >= text.Length)
            {
                throw new FormatException("JSON: объект не закрыт");
            }
            if (text[index] == ',')
            {
                index++;
                continue;
            }
            if (text[index] == '}')
            {
                index++;
                return result;
            }
            throw new FormatException("JSON: ожидалось ',' или '}' в позиции " + index);
        }
    }

    private static List<object> ParseArray(string text, ref int index)
    {
        List<object> result = new List<object>();
        index++;
        SkipWhitespace(text, ref index);
        if (index < text.Length && text[index] == ']')
        {
            index++;
            return result;
        }
        while (true)
        {
            result.Add(ParseValue(text, ref index));
            SkipWhitespace(text, ref index);
            if (index >= text.Length)
            {
                throw new FormatException("JSON: массив не закрыт");
            }
            if (text[index] == ',')
            {
                index++;
                continue;
            }
            if (text[index] == ']')
            {
                index++;
                return result;
            }
            throw new FormatException("JSON: ожидалось ',' или ']' в позиции " + index);
        }
    }

    private static string ParseString(string text, ref int index)
    {
        StringBuilder builder = new StringBuilder();
        index++;
        while (index < text.Length)
        {
            char c = text[index++];
            if (c == '"')
            {
                return builder.ToString();
            }
            if (c != '\\')
            {
                builder.Append(c);
                continue;
            }
            if (index >= text.Length)
            {
                throw new FormatException("JSON: обрыв escape-последовательности");
            }
            char escape = text[index++];
            switch (escape)
            {
                case '"': builder.Append('"'); break;
                case '\\': builder.Append('\\'); break;
                case '/': builder.Append('/'); break;
                case 'b': builder.Append('\b'); break;
                case 'f': builder.Append('\f'); break;
                case 'n': builder.Append('\n'); break;
                case 'r': builder.Append('\r'); break;
                case 't': builder.Append('\t'); break;
                case 'u':
                    if (index + 4 > text.Length)
                    {
                        throw new FormatException("JSON: битый \\u escape");
                    }
                    builder.Append((char)int.Parse(text.Substring(index, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    index += 4;
                    break;
                default:
                    throw new FormatException("JSON: неизвестный escape \\" + escape);
            }
        }
        throw new FormatException("JSON: строка не закрыта");
    }

    private static object ParseNumber(string text, ref int index)
    {
        int start = index;
        while (index < text.Length && "+-0123456789.eE".IndexOf(text[index]) >= 0)
        {
            index++;
        }
        string token = text.Substring(start, index - start);
        if (token.Length == 0)
        {
            throw new FormatException("JSON: неожиданный символ в позиции " + start);
        }
        double value = double.Parse(token, CultureInfo.InvariantCulture);
        if (token.IndexOf('.') < 0 && token.IndexOf('e') < 0 && token.IndexOf('E') < 0
            && value >= long.MinValue && value <= long.MaxValue)
        {
            return (long)value;
        }
        return value;
    }

    private static void Expect(string text, ref int index, string token)
    {
        if (index + token.Length > text.Length || string.CompareOrdinal(text, index, token, 0, token.Length) != 0)
        {
            throw new FormatException("JSON: ожидалось " + token + " в позиции " + index);
        }
        index += token.Length;
    }

    private static void SkipWhitespace(string text, ref int index)
    {
        while (index < text.Length && char.IsWhiteSpace(text[index]))
        {
            index++;
        }
    }
}
