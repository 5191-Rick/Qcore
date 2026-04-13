namespace QCore.QM.Common.Exceptions
{
    
    public class AppointmentCheckInTooEarlyException : Exception
    {
        public AppointmentCheckInTooEarlyException()
        {
        }

        public AppointmentCheckInTooEarlyException(string message)
            : base(message)
        {
        }

        public AppointmentCheckInTooEarlyException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
