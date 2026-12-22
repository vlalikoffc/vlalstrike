using System;

namespace Vlbs.Protocol
{
    public sealed class VlbsProtocolException : Exception
    {
        public VlbsErrorCode ErrorCode { get; }

        public VlbsProtocolException(string message, VlbsErrorCode errorCode = VlbsErrorCode.BadProtocol)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
