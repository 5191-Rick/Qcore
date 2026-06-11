using QCore.QM.DAL.Implementation;
using QCore.QM.Database;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class PhoneNumberMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly PhoneNumberMgr _mgr;

        public PhoneNumberMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            _mgr = new PhoneNumberMgr(
                _context,
                QueueTestHelper.CreateMockLogger<PhoneNumberMgr>().Object);
        }

        [Theory]
        [InlineData("91234567", true)]
        [InlineData("81234567", true)]
        [InlineData("+6591234567", true)]
        [InlineData("71234567", false)]
        [InlineData("12345678", false)]
        [InlineData("9123456", false)]
        public void IsSingaporeMobileNumber_ValidatesFormat(string input, bool expected)
        {
            Assert.Equal(expected, _mgr.IsSingaporeMobileNumber(input));
        }

        [Theory]
        [InlineData("91234567", true)]
        [InlineData("not-a-number", false)]
        [InlineData("", false)]
        public void IsValidSgPhoneNumber_ValidatesNumber(string input, bool expected)
        {
            Assert.Equal(expected, _mgr.IsValidSgPhoneNumber(input));
        }

        [Fact]
        public void GetE164InternationalPhoneNumberFromSG_FormatsWithCountryCode()
        {
            var result = _mgr.GetE164InternationalPhoneNumberFromSG("91234567");

            Assert.Equal("+6591234567", result);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
