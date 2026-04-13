namespace QCore.QM.Common.Exceptions
{
    
    public class AppointmentCheckInWhenCanceledException : Exception
    {
        public AppointmentCheckInWhenCanceledException()
        {
        }

        public AppointmentCheckInWhenCanceledException(string message)
            : base(message)
        {
        }

        public AppointmentCheckInWhenCanceledException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
