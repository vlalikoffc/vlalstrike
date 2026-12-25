using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public sealed class MapJsonWriter
{
    private sealed class Container
    {
        public char Kind;
        public bool First = true;
    }

    private readonly StringBuilder _out = new StringBuilder();
    private readonly Stack<Container> _stack = new Stack<Container>();
    private bool _afterName;

    public MapJsonWriter StartObject()
    {
        BeginValue();
        _out.Append('{');
        _stack.Push(new Container { Kind = '{' });
        return this;
    }

    public MapJsonWriter EndObject()
    {
        EndContainer('{', '}');
        return this;
    }

    public MapJsonWriter StartArray()
    {
        BeginValue();
        _out.Append('[');
        _stack.Push(new Container { Kind = '[' });
        return this;
    }

    public MapJsonWriter EndArray()
    {
        EndContainer('[', ']');
        return this;
    }

    public MapJsonWriter Name(string name)
    {
        Container top = _stack.Peek();
        if (top.Kind != '{')
        {
            throw new InvalidOperationException("Имя свойства только у объекта: " + name);
        }
        if (!top.First)
        {
            _out.Append(',');
        }
        top.First = false;
        _out.Append('\n').Append(' ', _stack.Count * 2);
        AppendQuoted(name);
        _out.Append(": ");
        _afterName = true;
        return this;
    }

    public MapJsonWriter String(string value)
    {
        BeginValue();
        AppendQuoted(value ?? string.Empty);
        return this;
    }

    public MapJsonWriter Number(int value)
    {
        BeginValue();
        _out.Append(value.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    public MapJsonWriter Number(long value)
    {
        BeginValue();
        _out.Append(value.ToString(CultureInfo.InvariantCulture));
        return this;
    }

    public MapJsonWriter Float(float value)
    {
        BeginValue();
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            _out.Append("null");
        }
        else
        {
            _out.Append(value.ToString("R", CultureInfo.InvariantCulture));
        }
        return this;
    }

    public MapJsonWriter Bool(bool value)
    {
        BeginValue();
        _out.Append(value ? "true" : "false");
        return this;
    }

    public MapJsonWriter Null()
    {
        BeginValue();
        _out.Append("null");
        return this;
    }

    public override string ToString()
    {
        if (_stack.Count != 0)
        {
            throw new InvalidOperationException("JSON не закрыт: осталось контейнеров " + _stack.Count);
        }
        return _out.ToString();
    }

    private void BeginValue()
    {
        if (_afterName)
        {
            _afterName = false;
            return;
        }
        if (_stack.Count == 0)
        {
            return;
        }
        Container top = _stack.Peek();
        if (top.Kind == '{')
        {
            throw new InvalidOperationException("Значение в объекте без Name");
        }
        if (!top.First)
        {
            _out.Append(',');
        }
        top.First = false;
        _out.Append('\n').Append(' ', _stack.Count * 2);
    }

    private void EndContainer(char open, char close)
    {
        if (_stack.Count == 0 || _stack.Peek().Kind != open)
        {
            throw new InvalidOperationException("Неверное закрытие JSON-контейнера");
        }
        Container top = _stack.Pop();
        if (!top.First)
        {
            _out.Append('\n').Append(' ', _stack.Count * 2);
        }
        _out.Append(close);
    }

    private void AppendQuoted(string value)
    {
        _out.Append('"');
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            switch (c)
            {
                case '"': _out.Append("\\\""); break;
                case '\\': _out.Append("\\\\"); break;
                case '\n': _out.Append("\\n"); break;
                case '\r': _out.Append("\\r"); break;
                case '\t': _out.Append("\\t"); break;
                case '\b': _out.Append("\\b"); break;
                case '\f': _out.Append("\\f"); break;
                default:
                    if (c < 0x20)
                    {
                        _out.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        _out.Append(c);
                    }
                    break;
            }
        }
        _out.Append('"');
    }
}
