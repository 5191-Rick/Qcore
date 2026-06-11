using AutoMapper;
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
    public class ServiceControllerTests
    {
        private readonly Mock<IQCoreServiceMgr> _serviceMgr = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<IQCoreAuditMgr> _auditMgr = new();
        private readonly Mock<IQCoreUserMgr> _userMgr = new();
        private readonly Mock<INodaClock> _clock = new();
        private readonly ServiceController _controller;

        public ServiceControllerTests()
        {
            _userMgr.Setup(u => u.GetAsync(It.IsAny<int>()))
                .ReturnsAsync(new User { Id = 1, DisplayName = "Tester" });

            _controller = new ServiceController(
                _serviceMgr.Object,
                _mapper.Object,
                _auditMgr.Object,
                _clock.Object,
                _userMgr.Object).WithAuthenticatedUser();
        }

        [Fact]
        public async Task Get_ReturnsMappedDtoFromManager()
        {
            var guid = Guid.NewGuid();
            var service = new Service { Guid = guid, Name = "Enquiry" };
            var dto = new QCoreServiceDto { Guid = guid, Name = "Enquiry" };
            _serviceMgr.Setup(m => m.GetAsync(guid)).ReturnsAsync(service);
            _mapper.Setup(m => m.Map<QCoreServiceDto>(service)).Returns(dto);

            var result = await _controller.Get(guid);

            Assert.Equal(dto, result);
            _serviceMgr.Verify(m => m.GetAsync(guid), Times.Once);
        }

        [Fact]
        public async Task GetList_ReturnsMappedListFromManager()
        {
            var services = new List<Service> { new() { Name = "A" }, new() { Name = "B" } };
            var dtos = new List<QCoreServiceDto> { new() { Name = "A" }, new() { Name = "B" } };
            _serviceMgr.Setup(m => m.GetListAsync()).ReturnsAsync(services);
            _mapper.Setup(m => m.Map<List<QCoreServiceDto>>(services)).Returns(dtos);

            var result = await _controller.GetList();

            Assert.Equal(2, result.Count);
            _serviceMgr.Verify(m => m.GetListAsync(), Times.Once);
        }

        [Fact]
        public async Task Create_DelegatesToManagerAndReturnsDto()
        {
            var input = new QCoreServiceCreateDto { Name = "New", QueuePrefix = "N" };
            var service = new Service { Guid = Guid.NewGuid(), Name = "New" };
            var dto = new QCoreServiceDto { Guid = service.Guid, Name = "New" };
            _serviceMgr.Setup(m => m.CreateAsync(input)).ReturnsAsync(service);
            _mapper.Setup(m => m.Map<QCoreServiceDto>(service)).Returns(dto);

            var result = await _controller.Create(input);

            Assert.Equal(dto, result);
            _serviceMgr.Verify(m => m.CreateAsync(input), Times.Once);
        }

        [Fact]
        public async Task Edit_DelegatesToManagerAndReturnsDto()
        {
            var input = new QCoreServiceEditDto { Guid = Guid.NewGuid(), Name = "Edited" };
            var existing = new Service { Guid = input.Guid, Name = "Old" };
            var edited = new Service { Guid = input.Guid, Name = "Edited" };
            var dto = new QCoreServiceDto { Guid = input.Guid, Name = "Edited" };
            _serviceMgr.Setup(m => m.GetAsync(input.Guid)).ReturnsAsync(existing);
            _serviceMgr.Setup(m => m.EditAsync(input)).ReturnsAsync(edited);
            _mapper.Setup(m => m.Map<QCoreServiceDto>(It.IsAny<Service>())).Returns(dto);

            var result = await _controller.Edit(input);

            Assert.Equal("Edited", result.Name);
            _serviceMgr.Verify(m => m.EditAsync(input), Times.Once);
        }

        [Fact]
        public async Task Delete_WhenManagerDeletes_ReturnsTrue()
        {
            var guid = Guid.NewGuid();
            _serviceMgr.Setup(m => m.GetAsync(guid)).ReturnsAsync(new Service { Guid = guid });
            _serviceMgr.Setup(m => m.DeleteAsync(guid)).ReturnsAsync(true);
            _mapper.Setup(m => m.Map<QCoreServiceDto>(It.IsAny<Service>()))
                .Returns(new QCoreServiceDto { Guid = guid });

            var result = await _controller.Delete(guid);

            Assert.True(result);
            _serviceMgr.Verify(m => m.DeleteAsync(guid), Times.Once);
        }
    }
}
