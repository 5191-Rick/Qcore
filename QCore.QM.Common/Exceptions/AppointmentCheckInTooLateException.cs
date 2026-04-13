namespace QCore.QM.Common.Exceptions
{
    
    public class AppointmentCheckInTooLateException : Exception
    {
        public AppointmentCheckInTooLateException()
        {
        }

        public AppointmentCheckInTooLateException(string message)
            : base(message)
        {
        }

        public AppointmentCheckInTooLateException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
