namespace QCore.QM.Common.Exceptions
{
    
    public class AppointmentAlreadyCheckedInException : Exception
    {
        public AppointmentAlreadyCheckedInException()
        {
        }

        public AppointmentAlreadyCheckedInException(string message)
            : base(message)
        {
        }

        public AppointmentAlreadyCheckedInException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
