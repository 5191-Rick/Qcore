namespace QCore.QM.Common.Exceptions
{
    
    public class OtpExpiredException : Exception
    {
        public OtpExpiredException()
        {
        }

        public OtpExpiredException(string message)
            : base(message)
        {
        }

        public OtpExpiredException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
