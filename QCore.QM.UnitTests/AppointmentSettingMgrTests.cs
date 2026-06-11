using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.UnitTests.UnitTestHelper;
using Xunit;

namespace QCore.QM.UnitTests
{
    public class AppointmentSettingMgrTests : IDisposable
    {
        private readonly QCoreContext _context;
        private readonly AppointmentTestHelper.AppointmentStack _stack;

        public AppointmentSettingMgrTests()
        {
            _context = QueueTestHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
            _stack = AppointmentTestHelper.CreateAppointmentStack(_context);
        }

        [Fact]
        public async Task GetGlobalAppointmentSettingAsync_ReturnsSeededGlobalSetting()
        {
            var result = await _stack.SettingMgr.GetGlobalAppointmentSettingAsync();

            Assert.True(result.IsGlobalSetting);
            Assert.Null(result.ServiceId);
            Assert.Equal(60, result.IntervalMins);
        }

        [Fact]
        public async Task RetrieveAppropriateSettingsAsync_WithNullService_ReturnsGlobalSetting()
        {
            var result = await _stack.SettingMgr.RetrieveAppropriateSettingsAsync(null);

            Assert.True(result.IsGlobalSetting);
        }

        [Fact]
        public async Task RetrieveAppropriateSettingsAsync_WithServiceOverride_AppliesServiceValues()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            _context.AppointmentSettings.Add(new AppointmentSetting
            {
                IsGlobalSetting = false,
                ServiceId = service.Id,
                IntervalMins = 15,
                AppointmentPerSlot = 9
            });
            await _context.SaveChangesAsync();

            var result = await _stack.SettingMgr.RetrieveAppropriateSettingsAsync(service);

            Assert.Equal(15, result.IntervalMins);
            Assert.Equal(9, result.AppointmentPerSlot);
        }

        [Fact]
        public async Task GetServiceAppointmentSettingAsync_ServiceDoesNotAllowAppointments_Throws()
        {
            var service = new Service
            {
                Guid = Guid.NewGuid(),
                Name = "WalkInOnly",
                QueuePrefix = "W",
                QueueStartRange = "0001",
                QueueEndRange = "0099",
                AllowAppointments = false,
                IsDeleted = false
            };
            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();

            await Assert.ThrowsAsync<ArgumentException>(
                () => _stack.SettingMgr.GetServiceAppointmentSettingAsync(service.Guid));
        }

        [Fact]
        public async Task GetServiceAppointmentSettingAsync_NoStoredSetting_ReturnsEmptySetting()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);

            var result = await _stack.SettingMgr.GetServiceAppointmentSettingAsync(service.Guid);

            Assert.Equal(0, result.Id);
            Assert.Equal(service.Id, result.ServiceId);
        }

        [Fact]
        public async Task EditGlobalAppointmentSettingAsync_UpdatesStoredValues()
        {
            var input = new EditGlobalAppointmentSettingDto
            {
                StartTimeSG = new TimeOnly(9, 0),
                IntervalMins = 45,
                TimeslotNumber = 8,
                AppointmentPerSlot = 5,
                AvailableDaysAhead = 21,
                BlockOutDays = 2,
                EarlyThresholdMins = 15,
                LateThresholdMins = 30
            };

            var result = await _stack.SettingMgr.EditGlobalAppointmentSettingAsync(input);

            Assert.Equal(45, result.IntervalMins);
            Assert.Equal(5, result.AppointmentPerSlot);

            var fromDb = await _context.AppointmentSettings.AsNoTracking()
                .SingleAsync(a => a.IsGlobalSetting);
            Assert.Equal(45, fromDb.IntervalMins);
            Assert.Equal(21, fromDb.AvailableDaysAhead);
        }

        [Fact]
        public async Task EditServiceAppointmentSettingAsync_CreatesNewServiceSetting()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            var input = new EditServiceAppointmentSettingDto
            {
                ServiceGuid = service.Guid,
                IntervalMins = 20,
                AppointmentPerSlot = 4
            };

            var result = await _stack.SettingMgr.EditServiceAppointmentSettingAsync(input);

            Assert.False(result.IsGlobalSetting);
            Assert.Equal(service.Id, result.ServiceId);
            Assert.Equal(20, result.IntervalMins);

            var stored = await _context.AppointmentSettings.AsNoTracking()
                .SingleOrDefaultAsync(a => a.ServiceId == service.Id && !a.IsGlobalSetting);
            Assert.NotNull(stored);
        }

        [Fact]
        public async Task EditServiceAppointmentSettingAsync_ServiceDoesNotAllowAppointments_Throws()
        {
            var service = new Service
            {
                Guid = Guid.NewGuid(),
                Name = "NoAppt",
                QueuePrefix = "N",
                QueueStartRange = "0001",
                QueueEndRange = "0099",
                AllowAppointments = false,
                IsDeleted = false
            };
            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();

            var input = new EditServiceAppointmentSettingDto { ServiceGuid = service.Guid };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _stack.SettingMgr.EditServiceAppointmentSettingAsync(input));
        }

        [Fact]
        public async Task DeleteServiceAppointmentSettingAsync_RemovesStoredSetting()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);
            _context.AppointmentSettings.Add(new AppointmentSetting
            {
                IsGlobalSetting = false,
                ServiceId = service.Id,
                IntervalMins = 30
            });
            await _context.SaveChangesAsync();

            var result = await _stack.SettingMgr.DeleteServiceAppointmentSettingAsync(service.Guid);

            Assert.True(result);
            var stored = await _context.AppointmentSettings.AsNoTracking()
                .SingleOrDefaultAsync(a => a.ServiceId == service.Id && !a.IsGlobalSetting);
            Assert.Null(stored);
        }

        [Fact]
        public async Task DeleteServiceAppointmentSettingAsync_NoStoredSetting_ReturnsTrue()
        {
            var service = await AppointmentTestHelper.SeedAppointmentServiceAsync(_context);

            var result = await _stack.SettingMgr.DeleteServiceAppointmentSettingAsync(service.Guid);

            Assert.True(result);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
