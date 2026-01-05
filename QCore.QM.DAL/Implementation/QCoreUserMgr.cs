using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.Identity;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreUserMgr : UserManager<User>, IQCoreUserMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreUserMgr> _logger;
        private readonly IQCoreModuleMgr _moduleMgr;

        public QCoreUserMgr(QCoreContext context, ILogger<QCoreUserMgr> logger, IUserStore<User> userStore, 
            IUserStore<User> store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<User> passwordHasher,
            IEnumerable<IUserValidator<User>> userValidators,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services, 
            IQCoreModuleMgr moduleMgr) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
        {
            _context = context;
            _logger = logger;
            _moduleMgr = moduleMgr;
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
                                    .Include(x => x.Modules)
                                    .Where(u => !u.IsDeleted)
                                    .ToListAsync();
        }

        public async Task<User?> FindByUsernameAsync(string username)
        {
            var user = await Store.FindByNameAsync(username, CancellationToken.None);

            return user;
        }

        public async Task<bool> HasModulePermissionAsync(Guid guid, ModuleEnum module)
        {
            var user = await RetrieveUserAsync(guid);

            if (user.IsSuperAdmin)
            {
                return true;
            }

            return user.Modules.Any(m => m.Id == (int)module);
        }

        public virtual async Task<User> CreateAsync(RegisterRequestDto data)
        {
            var username = data.UserName;

            if (string.IsNullOrEmpty(username))
            {
                throw new ArgumentException("Invalid user name!");
            }

            var user = new User();
            await Store.SetUserNameAsync(user, username, CancellationToken.None);
            user.DisplayName = data.DisplayName; 
            user.IsSuperAdmin = data.IsSuperAdmin;
            user.Modules = await RetrieveMappedModules(data.MappedModulesIdList);

            var result = await CreateAsync(user, data.Password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(result.ToString());
            }

            return user;
        }

        public virtual async Task<User> EditAsync(EditUserRequestDto data)
        {
            var user = await RetrieveUserAsync(data.Guid, asTrackable: true);
            await SetUserNameAsync(user, data.UserName);
            user.DisplayName = data.DisplayName; 
            user.IsSuperAdmin = data.IsSuperAdmin;
            user.Modules = await RetrieveMappedModules(data.MappedModulesIdList);

            await UpdateAsync(user);

            var editedUser = await GetAsync(data.Guid);

            return editedUser;
        }

        public async Task<User> ChangePasswordAsync(User user, ChangePasswordDto data)
        {
            var trackedUser = await RetrieveUserAsync(user.Guid, asTrackable: true);

            var verifyPasswordResult = await CheckPasswordAsync(trackedUser, data.OldPassword);
            if (!verifyPasswordResult)
                throw new InvalidOperationException("Unable to process user");

            var token = await GeneratePasswordResetTokenAsync(trackedUser);
            var result = await ResetPasswordAsync(trackedUser, token, data.NewPassword);

            if (!result.Succeeded)
            {
                string errorMsg = "";
                foreach (var e in result.Errors)
                {
                    errorMsg += e.Description + "\n";
                }
                throw new InvalidOperationException(errorMsg);
            }

            var editedUser = await GetAsync(user.Guid);
            return editedUser;
        }

        public async Task<User> AdminChangePasswordAsync(AdminChangePasswordDto data)
        {
            var user = await RetrieveUserAsync(data.Guid, asTrackable: true);
            var token = await GeneratePasswordResetTokenAsync(user);
            var result = await ResetPasswordAsync(user, token, data.NewPassword);

            if (!result.Succeeded)
            {
                string errorMsg = "";
                foreach (var e in result.Errors)
                {
                    errorMsg += e.Description + "\n";
                }
                throw new InvalidOperationException(errorMsg);
            }

            var editedUser = await GetAsync(data.Guid);
            return editedUser;
        }

        public async Task<bool> DeleteAsync(Guid guid)
        {
            var user = await RetrieveUserAsync(guid, asTrackable: true);

            user.IsDeleted = true;
            await UpdateAsync(user);
            //var result = await DeleteAsync(user);

            return true;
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
                                        .Include(u => u.Modules)
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var user = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if(user == null)
            {
                var errorMsg = $"Unable to find user";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && user.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted user";
                throw new InvalidOperationException(errorMsg);
            }

            return user;
        }

        protected virtual async Task<List<Database.Module>> RetrieveMappedModules(List<int> mappedModulesIdList)
        {
            List<Database.Module> moduleList = await _context.Modules
                                                                .AsTracking()
                                                                .Where(s => mappedModulesIdList.Contains(s.Id) && s.IsAccessibleInPortal).ToListAsync();

            if (moduleList.Count != mappedModulesIdList.Count)
            {
                var differenceSet = mappedModulesIdList.ExceptBy(moduleList.Select(sp => sp.Id), (guid) => guid);

                throw new ArgumentException($"Unable to find mapped modules with ids {{{String.Join(",", differenceSet)}}}");
            }

            return moduleList;
        }
    }
}
