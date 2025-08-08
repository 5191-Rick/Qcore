using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreUserMgr : IQCoreUserMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreUserMgr> _logger;

        private IUserStore<User> _userStore; 

        public QCoreUserMgr(QCoreContext context, ILogger<QCoreUserMgr> logger, IUserStore<User> userStore)
        {
            _context = context;
            _logger = logger;
            _userStore = userStore;
        }

        public async Task<User> GetAsync(Guid guid)
        {
            var user = await RetrieveUserAsync(guid);

            return user;
        }

        public async Task<User> GetAsync(int id)
        {
            var user = await RetrieveUserAsync(id);

            return user;
        }

        public async Task<List<User>> GetListAsync()
        {
            return await _context.Users
                                    .Where(u => !u.IsDeleted)
                                    .ToListAsync();
        }

        public virtual async Task<User> CreateAsync(QCoreKioskCreateDto data)
        {
            //Use the register API created by identity API instead
            throw new NotImplementedException();
        }

        public virtual async Task<User> EditAsync(QCoreKioskEditDto data)
        {
            //Use the update API created by identity API instead
            throw new NotImplementedException();
        }

        protected virtual async Task<User> RetrieveUserAsync(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveUserHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<User> RetrieveUserAsync(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveUserHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<User> RetrieveUserHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Users
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var user = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if(user == null)
            {
                var errorMsg = $"Unable to find user with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && user.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted user of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return user;
        }
    }
}
