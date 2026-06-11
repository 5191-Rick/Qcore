using AutoMapper;
using EMS.API.Hubs;
using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Moq;
using QCore.Controllers;
using QCore.QM.Clock.Interface;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class ServicePointControllerTests
    {
        private readonly Mock<IQCoreServicePointMgr> _spMgr = new();
        private readonly Mock<IQCoreServiceMgr> _serviceMgr = new();
        private readonly Mock<IQCoreUserMgr> _userMgr = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<IQCoreAuditMgr> _auditMgr = new();
        private readonly Mock<IQCoreQueueMgr> _queueMgr = new();
        private readonly ServicePointController _controller;

        public ServicePointControllerTests()
        {
            _userMgr.Setup(u => u.GetAsync(It.IsAny<int>()))
                .ReturnsAsync(new User { Id = 1, DisplayName = "Tester" });

            _controller = new ServicePointController(
                _spMgr.Object,
                _serviceMgr.Object,
                _userMgr.Object,
                _mapper.Object,
                _auditMgr.Object,
                new Mock<INodaClock>().Object,
                _queueMgr.Object,
                Mock.Of<IHubContext<DisplayHub, IDisplayHub>>(),
                Mock.Of<IHubContext<KioskHub, IKioskHub>>(),
                Mock.Of<IHubContext<ETicketHub, IETicketHub>>(),
                QueueTestHelper.CreateMockLogger<ServicePointController>().Object)
                .WithAuthenticatedUser();
        }

        [Fact]
        public async Task Get_ReturnsMappedDto()
        {
            var guid = Guid.NewGuid();
            var sp = new ServicePoint { Guid = guid, Name = "Counter 1" };
            var dto = new QCoreServicePointDto { Guid = guid, Name = "Counter 1" };
            _spMgr.Setup(m => m.GetAsync(guid)).ReturnsAsync(sp);
            _mapper.Setup(m => m.Map<QCoreServicePointDto>(sp)).Returns(dto);

            var result = await _controller.Get(guid);

            Assert.Equal(dto, result);
        }

        [Fact]
        public async Task GetList_ReturnsMappedList()
        {
            var sps = new List<ServicePoint> { new() { Name = "A" } };
            var dtos = new List<QCoreServicePointDto> { new() { Name = "A" } };
            _spMgr.Setup(m => m.GetListAsync()).ReturnsAsync(sps);
            _mapper.Setup(m => m.Map<List<QCoreServicePointDto>>(sps)).Returns(dtos);

            var result = await _controller.GetList();

            Assert.Single(result);
        }

        [Fact]
        public async Task GetQueueList_ValidPagination_ReturnsMappedList()
        {
            var guid = Guid.NewGuid();
            var queues = new List<Queue> { new() { QueueNumber = "A001" } };
            var dtos = new List<QCoreQueueDto> { new() { QueueNumber = "A001" } };
            _spMgr.Setup(m => m.GetQueueListAsync(guid)).ReturnsAsync(queues);
            _mapper.Setup(m => m.Map<List<QCoreQueueDto>>(queues)).Returns(dtos);

            var result = await _controller.GetQueueList(guid);

            Assert.Single(result);
        }

        [Fact]
        public async Task GetQueueList_InvalidPageNumber_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _controller.GetQueueList(Guid.NewGuid(), pageNum: 0));
        }

        [Fact]
        public async Task SearchQueues_ReturnsMappedList()
        {
            var queues = new List<Queue> { new() { QueueNumber = "A001" } };
            var dtos = new List<QCoreQueueDto> { new() { QueueNumber = "A001" } };
            _queueMgr.Setup(m => m.SearchActiveQueues("A0")).ReturnsAsync(queues);
            _mapper.Setup(m => m.Map<List<QCoreQueueDto>>(queues)).Returns(dtos);

            var action = await _controller.SearchQueues("A0");

            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var value = Assert.IsType<List<QCoreQueueDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task CallNextQueue_WhenNoQueueAvailable_ReturnsBadRequest()
        {
            var guid = Guid.NewGuid();
            _spMgr.Setup(m => m.CallNextQueueAsync(guid, It.IsAny<User>()))
                .ReturnsAsync((Queue?)null);

            var action = await _controller.CallNextQueue(guid);

            Assert.IsType<BadRequestObjectResult>(action.Result);
        }
    }
}
