namespace QCore.QM.DTO.ServicePoint
{
    public class OtpDto
    {
        public Guid Guid { get; set; }
        public string Prefix { get; set; } = null!;
        public int Tries { get; set; }
        public int MaxTries { get; set; }
    }
}
