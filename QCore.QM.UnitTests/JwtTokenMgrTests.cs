using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Implementation;
using QCore.QM.UnitTests.UnitTestHelper;
using System.Security.Claims;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class JwtTokenMgrTests
    {           
        private readonly JwtTokenMgr _jwtTokenMgr;
        private readonly INodaClock _clock;

        public JwtTokenMgrTests()
        {
            var configuration = JwtTestHelper.CreateJwtConfiguration();
            var logger = QueueTestHelper.CreateMockLogger<JwtTokenMgr>().Object;
            _clock = QueueTestHelper.CreateMockClock(Instant.FromUtc(2025, 4, 24, 11, 0)).Object;
            _jwtTokenMgr = new JwtTokenMgr(logger, configuration, _clock);
        }

        [Fact]
        public async Task CreateJwtTokenAsync_ReturnsNonEmptyToken()
        {
            var claims = new[]
            {
                Tuple.Create(ClaimTypes.NameIdentifier, "42"),
                Tuple.Create(ClaimTypes.Name, "tester")
            };

            var token = await _jwtTokenMgr.CreateJwtTokenAsync(
                claims, Duration.FromMinutes(30));

            Assert.False(string.IsNullOrWhiteSpace(token));
            Assert.Contains('.', token);
        }

        [Fact]
        public async Task VerifyJwtTokenAsync_WithValidToken_ReturnsClaims()
        {
            var claims = new[]
            {
                Tuple.Create("role", "admin"),
                Tuple.Create(ClaimTypes.Name, "tester")
            };

            var token = await _jwtTokenMgr.CreateJwtTokenAsync(
                claims, Duration.FromHours(1));

            var result = await _jwtTokenMgr.VerifyJwtTokenAsync(token);

            Assert.Contains(result.Values, v => v?.ToString() == "admin");
            Assert.Contains(result.Values, v => v?.ToString() == "tester");
        }

        [Fact]
        public async Task VerifyJwtTokenAsync_WithTamperedToken_Throws()
        {
            var token = await _jwtTokenMgr.CreateJwtTokenAsync(
                new[] { Tuple.Create("id", "1") },
                Duration.FromMinutes(10));

            var parts = token.Split('.');
            var tampered = parts[0] + "." + parts[1] + ".invalidsignature";

            await Assert.ThrowsAnyAsync<Exception>(
                () => _jwtTokenMgr.VerifyJwtTokenAsync(tampered));
        }

        [Fact]
        public async Task VerifyJwtTokenAsync_WithExpiredToken_Throws()
        {
            var token = await _jwtTokenMgr.CreateJwtTokenAsync(
                new[] { Tuple.Create("id", "1") },
                Duration.FromSeconds(10));

            await Task.Delay(1500);

            await Assert.ThrowsAnyAsync<Exception>(
                () => _jwtTokenMgr.VerifyJwtTokenAsync(token));
        }
    }
}
