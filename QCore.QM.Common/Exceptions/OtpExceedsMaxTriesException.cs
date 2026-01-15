namespace QCore.QM.Common.Exceptions
{
    
    public class OtpExceedsMaxTriesException : Exception
    {
        public OtpExceedsMaxTriesException()
        {
        }

        public OtpExceedsMaxTriesException(string message)
            : base(message)
        {
        }

        public OtpExceedsMaxTriesException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
