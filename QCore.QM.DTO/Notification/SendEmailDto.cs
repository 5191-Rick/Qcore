namespace QCore.QM.DTO.ServicePoint
{
    public class SendEmailDto
    {
        public string To { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public string CcEmail { get; set; } = null!;
        public string BccEmail { get; set; } = null!;
        public List<EmailAttachmentDto> Attachments { get; set; } = new List<EmailAttachmentDto>();
    }

    public class EmailAttachmentDto
    {
        public string Filename { get; set; } = null!;
        public byte[] Data { get; set; } = null!;
    }
}
