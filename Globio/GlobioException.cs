using System;
namespace Globio {
    public class GlobioException : Exception {
        public string ErrorCode { get; }
        public GlobioException(string message, string errorCode) : base(message) { ErrorCode = errorCode; }
    }
}
