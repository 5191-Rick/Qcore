using Microsoft.EntityFrameworkCore;
using Moq;
using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.Common.Exceptions;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class OtpMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly OtpMgr _mgr;
        private readonly Mock<ISmsMgr> _smsMgr = new();
        private readonly INodaClock _clock;
        private readonly Instant _now = AppointmentTestHelper.DefaultInstant;

        public OtpMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            JwtTestHelper.EnsureReferenceData(_context);
            _clock = AppointmentTestHelper.CreateRealClock();

            _mgr = new OtpMgr(
                _context,
                QueueTestHelper.CreateMockLogger<OtpMgr>().Object,
                JwtTestHelper.CreateMockConfiguration(),
                _clock,
                _smsMgr.Object,
                new PhoneNumberMgr(_context, QueueTestHelper.CreateMockLogger<PhoneNumberMgr>().Object));
        }

        private async Task<OTP> SeedOtpAsync(
            string value = "123456",
            Instant? expiry = null,
            int tries = 0,
            bool isInvalidated = false,
            bool isSuccessful = false,
            string contact = "+6591234567",
            int purposeId = (int)OtpPurposeEnum.Appointment)
        {
            var otp = new OTP
            {
                Guid = Guid.NewGuid(),
                Value = value,
                Prefix = "A001",
                Contact = contact,
                CreateTimestampUTC = _now,
                ExpiryTimestampUTC = expiry ?? _now.Plus(Duration.FromMinutes(5)),
                Tries = tries,
                IsInvalidated = isInvalidated,
                IsSuccessful = isSuccessful,
                OtpPurposeId = purposeId
            };

            await _context.Otps.AddAsync(otp);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
            return otp;
        }

        [Fact]
        public async Task GetOtpMaxTries_ReturnsConfiguredLimit()
        {
            Assert.Equal(3, _mgr.GetOtpMaxTries());
        }

        [Fact]
        public async Task CreateOtpAsync_ValidContact_PersistsOtpAndSendsSms()
        {
            var otp = await _mgr.CreateOtpAsync("91234567", OtpPurposeEnum.Appointment);

            Assert.True(otp.Id > 0);
            Assert.Equal("+6591234567", otp.Contact);
            Assert.Equal(6, otp.Value.Length);
            _smsMgr.Verify(s => s.SendSmsAsync(It.IsAny<SendSmsDto>()), Times.Once);
        }

        [Fact]
        public async Task CreateOtpAsync_InvalidContact_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _mgr.CreateOtpAsync("12345", OtpPurposeEnum.Appointment));
        }

        [Fact]
        public async Task GetOtpAsync_ExistingGuid_ReturnsOtp()
        {
            var seeded = await SeedOtpAsync();

            var result = await _mgr.GetOtpAsync(seeded.Guid);

            Assert.NotNull(result);
            Assert.Equal(seeded.Value, result!.Value);
        }

        [Fact]
        public async Task GetOtpAsync_UnknownGuid_ReturnsNull()
        {
            var result = await _mgr.GetOtpAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task VerifyOtpAsync_CorrectValue_ReturnsTrueAndMarksSuccessful()
        {
            var seeded = await SeedOtpAsync(value: "654321");

            var result = await _mgr.VerifyOtpAsync(seeded.Guid, "654321");

            Assert.True(result);
            var stored = await _context.Otps.AsNoTracking().SingleAsync(o => o.Id == seeded.Id);
            Assert.True(stored.IsSuccessful);
            Assert.NotNull(stored.SuccessTimestampUTC);
        }

        [Fact]
        public async Task VerifyOtpAsync_WrongValue_ReturnsFalseAndIncrementsTries()
        {
            var seeded = await SeedOtpAsync(value: "654321", tries: 0);

            var result = await _mgr.VerifyOtpAsync(seeded.Guid, "000000");

            Assert.False(result);
            var stored = await _context.Otps.AsNoTracking().SingleAsync(o => o.Id == seeded.Id);
            Assert.Equal(1, stored.Tries);
            Assert.False(stored.IsSuccessful);
        }

        [Fact]
        public async Task VerifyOtpAsync_UnknownGuid_ReturnsFalse()
        {
            var result = await _mgr.VerifyOtpAsync(Guid.NewGuid(), "123456");

            Assert.False(result);
        }

        [Fact]
        public async Task VerifyOtpAsync_Invalidated_ThrowsOtpInvalidatedException()
        {
            var seeded = await SeedOtpAsync(isInvalidated: true);

            await Assert.ThrowsAsync<OtpInvalidatedException>(
                () => _mgr.VerifyOtpAsync(seeded.Guid, "123456"));
        }

        [Fact]
        public async Task VerifyOtpAsync_MaxTriesReached_ThrowsOtpExceedsMaxTriesException()
        {
            var seeded = await SeedOtpAsync(tries: 3);

            await Assert.ThrowsAsync<OtpExceedsMaxTriesException>(
                () => _mgr.VerifyOtpAsync(seeded.Guid, "123456"));
        }

        [Fact]
        public async Task VerifyOtpAsync_Expired_ThrowsOtpExpiredException()
        {
            var seeded = await SeedOtpAsync(expiry: _now.Minus(Duration.FromMinutes(1)));

            await Assert.ThrowsAsync<OtpExpiredException>(
                () => _mgr.VerifyOtpAsync(seeded.Guid, "123456"));
        }

        [Fact]
        public async Task ResendOtpAsync_InvalidatesOldAndCreatesNew()
        {
            var seeded = await SeedOtpAsync();

            var newOtp = await _mgr.ResendOtpAsync(seeded.Guid, OtpPurposeEnum.Appointment);

            Assert.NotEqual(seeded.Id, newOtp.Id);
            var oldStored = await _context.Otps.AsNoTracking().SingleAsync(o => o.Id == seeded.Id);
            Assert.True(oldStored.IsInvalidated);
            _smsMgr.Verify(s => s.SendSmsAsync(It.IsAny<SendSmsDto>()), Times.Once);
        }

        [Fact]
        public async Task ResendOtpAsync_PurposeMismatch_ThrowsInvalidOperationException()
        {
            // Seeded OTP is for Appointment; requesting a resend under a different
            // purpose value triggers the mismatch guard.
            var seeded = await SeedOtpAsync(purposeId: (int)OtpPurposeEnum.Appointment);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _mgr.ResendOtpAsync(seeded.Guid, (OtpPurposeEnum)999));
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
