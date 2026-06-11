using Microsoft.AspNetCore.Mvc;
using Moq;
using NodaTime;
using QCore.Controllers;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.Identity;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class TimeZoneControllerTests
    {
        [Fact]
        public void Now_ReturnsClockNowAsString()
        {
            var instant = Instant.FromUtc(2025, 4, 23, 2, 0);
            var clock = new Mock<INodaClock>();
            clock.Setup(c => c.Now).Returns(instant);
            var controller = new TimeZoneController(clock.Object);

            var result = controller.Now();

            Assert.Equal(instant.ToString(), result);
        }
    }

    public class QCoreControllerTests
    {
        private readonly Mock<IQCoreUserMgr> _userMgr = new();
        private readonly Mock<IJwtTokenMgr> _jwtTokenMgr = new();
        private readonly QCoreController _controller;

        public QCoreControllerTests()
        {
            _controller = new QCoreController(
                _userMgr.Object,
                QueueTestHelper.CreateMockLogger<QCoreController>().Object,
                _jwtTokenMgr.Object);
        }

        [Fact]
        public void GetVersion_ReturnsNonEmptyVersion()
        {
            var version = _controller.GetVersion();

            Assert.False(string.IsNullOrWhiteSpace(version));
        }

        [Fact]
        public async Task GetUserContext_ReturnsCurrentUserDetails()
        {
            var user = new User { Id = 1, Guid = Guid.NewGuid(), DisplayName = "Alice" };
            _userMgr.Setup(u => u.GetAsync(1)).ReturnsAsync(user);
            _controller.WithAuthenticatedUser(1);

            var action = await _controller.GetUserContext();

            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var value = Assert.IsType<UserContextDto>(ok.Value);
            Assert.Equal(user.Guid, value.Guid);
            Assert.Equal("Alice", value.Username);
        }
    }
}
