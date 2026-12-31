using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;

public enum VlbsConnectionProtocol : byte
{
    Udp = 0,
    Tcp = 1,
    WebSocket = 4,
    WebSocketSecure = 5
}

public enum VlbsDebugLevel : byte
{
    OFF = 0,
    ERROR = 1,
    WARNING = 2,
    INFO = 3,
    ALL = 5
}

public enum VlbsStatusCode : short
{
    Exception = 1023,
    Connect = 1024,
    Disconnect = 1025,
    DisconnectByServer = 1026,
    DisconnectByServerLogic = 1027,
    DisconnectByServerUserLimit = 1028,
    EncryptionEstablished = 1029,
    EncryptionFailedToEstablish = 1030,
    ExceptionOnConnect = 1031,
    ExceptionOnReceive = 1032,
    SecurityExceptionOnConnect = 1033,
    SendError = 1034,
    TimeoutDisconnect = 1035
}

public enum VlbsPeerStateValue : byte
{
    Disconnected = 0,
    Connecting = 1,
    Connected = 2,
    Disconnecting = 4,
    InitializingApplication = 5
}

public class VlbsEventData
{
    public byte Code { get; set; }
    public VlbsProps Parameters { get; set; } = new VlbsProps();

    public object this[byte key]
    {
        get
        {
            object value;
            return Parameters.TryGetValue(key, out value) ? value : null;
        }
        set { Parameters[key] = value; }
    }

    public bool ContainsKey(byte key)
    {
        return Parameters.ContainsKey(key);
    }

    public override string ToString()
    {
        return "Event " + Code + ": " + VlbsSupport.DictionaryToString(Parameters);
    }

    public string ToStringFull()
    {
        return ToString();
    }
}

public class VlbsOperationResponse
{
    public byte OperationCode { get; set; }
    public short ReturnCode { get; set; }
    public string DebugMessage { get; set; } = string.Empty;
    public Dictionary<byte, object> Parameters { get; set; } = new Dictionary<byte, object>();

    public object this[byte key]
    {
        get
        {
            object value;
            return Parameters.TryGetValue(key, out value) ? value : null;
        }
        set { Parameters[key] = value; }
    }

    public override string ToString()
    {
        return "OperationResponse " + OperationCode + " ReturnCode: " + ReturnCode + " " + VlbsSupport.DictionaryToString(Parameters);
    }

    public string ToStringFull()
    {
        return ToString();
    }
}

public interface IVlbsPeerListener
{
    void DebugReturn(VlbsDebugLevel level, string message);
    void OnEvent(VlbsEventData eventData);
    void OnOperationResponse(VlbsOperationResponse operationResponse);
    void OnStatusChanged(VlbsStatusCode statusCode);
}

public class VlbsTrafficStatsGameLevel
{
    public int TotalOutgoingMessageCount { get; set; }
    public int TotalIncomingMessageCount { get; set; }
    public int TotalMessageCount { get { return TotalOutgoingMessageCount + TotalIncomingMessageCount; } }
    public int LongestDeltaBetweenSending { get; set; }
    public int LongestDeltaBetweenDispatching { get; set; }
    public int LongestEventCallback { get; set; }
    public byte LongestEventCallbackCode { get; set; }
    public int LongestOpResponseCallback { get; set; }
    public byte LongestOpResponseCallbackOpCode { get; set; }
}

public class VlbsTrafficStats
{
    public int TotalPacketsSent { get; set; }
    public int TotalPacketsReceived { get; set; }
    public int PacketLossByCrc { get; set; }

    public override string ToString()
    {
        return "packets sent: " + TotalPacketsSent + ", received: " + TotalPacketsReceived;
    }
}

public static class VlbsSupport
{
    public delegate int IntegerMillisecondsDelegate();

    public static string DictionaryToString(IDictionary dictionary)
    {
        return DictionaryToString(dictionary, true);
    }

    public static string DictionaryToString(IDictionary dictionary, bool includeTypes)
    {
        if (dictionary == null)
        {
            return "null";
        }
        StringBuilder builder = new StringBuilder("{");
        foreach (DictionaryEntry entry in dictionary)
        {
            if (builder.Length > 1)
            {
                builder.Append(", ");
            }
            builder.Append(entry.Key);
            builder.Append(": ");
            if (entry.Value == null)
            {
                builder.Append("null");
            }
            else if (includeTypes && !(entry.Value is string))
            {
                builder.Append(entry.Value);
                builder.Append(" (");
                builder.Append(entry.Value.GetType().Name);
                builder.Append(")");
            }
            else
            {
                builder.Append(entry.Value);
            }
        }
        return builder.Append('}').ToString();
    }

    public static List<MethodInfo> GetMethods(Type type, Type[] parameterTypes)
    {
        List<MethodInfo> result = new List<MethodInfo>();
        if (type == null)
        {
            return result;
        }
        MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        for (int i = 0; i < methods.Length; i++)
        {
            ParameterInfo[] parameters = methods[i].GetParameters();
            if (parameterTypes == null || parameters.Length == parameterTypes.Length)
            {
                result.Add(methods[i]);
            }
        }
        return result;
    }

    public static Thread StartBackgroundCalls(Func<int> frequentAction, int inMilliseconds, string threadName)
    {
        Thread thread = new Thread(delegate ()
        {
            while (true)
            {
                int sleep = frequentAction();
                if (sleep <= 0)
                {
                    sleep = inMilliseconds;
                }
                Thread.Sleep(sleep);
            }
        });
        thread.IsBackground = true;
        if (!string.IsNullOrEmpty(threadName))
        {
            thread.Name = threadName;
        }
        thread.Start();
        return thread;
    }

    public static Thread StartBackgroundCalls(Func<bool> frequentAction, int inMilliseconds, string threadName)
    {
        Thread thread = new Thread(delegate ()
        {
            while (frequentAction())
            {
                Thread.Sleep(inMilliseconds);
            }
        });
        thread.IsBackground = true;
        if (!string.IsNullOrEmpty(threadName))
        {
            thread.Name = threadName;
        }
        thread.Start();
        return thread;
    }
}
