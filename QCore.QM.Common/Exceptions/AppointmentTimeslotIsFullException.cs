namespace QCore.QM.Common.Exceptions
{
    
    public class AppointmentTimeslotIsFullException : Exception
    {
        public AppointmentTimeslotIsFullException()
        {
        }

        public AppointmentTimeslotIsFullException(string message)
            : base(message)
        {
        }

        public AppointmentTimeslotIsFullException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
