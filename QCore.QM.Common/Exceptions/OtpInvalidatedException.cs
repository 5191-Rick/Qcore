namespace QCore.QM.Common.Exceptions
{
    
    public class OtpInvalidatedException : Exception
    {
        public OtpInvalidatedException()
        {
        }

        public OtpInvalidatedException(string message)
            : base(message)
        {
        }

        public OtpInvalidatedException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
