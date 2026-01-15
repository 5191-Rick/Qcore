using NodaTime;

namespace QCore.QM.Database;

public partial class OTP
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public Instant CreateTimestampUTC { get; set; }
    public Instant? SuccessTimestampUTC { get; set; }
    public Instant ExpiryTimestampUTC { get; set; }
    public string Contact { get; set; } = null!;

    /// <summary>
    /// Prefix to show for users to determine which OTP is being validated
    /// </summary>
    public string Prefix { get; set; } = null!;
    public string Value { get; set; } = null!;
    public int Tries { get; set; }
    public bool IsSuccessful { get; set; }   

    /// <summary>
    /// OTP is canceled or otherwise made unusable for any reason that isn't based on tries or expiry
    /// </summary>
    public bool IsInvalidated { get; set; }   
    public Instant? InvalidatedTimestampUTC { get; set; }
    public int OtpPurposeId { get; set; }
    public virtual OtpPurpose OtpPurpose { get; set; } = null!;
}
