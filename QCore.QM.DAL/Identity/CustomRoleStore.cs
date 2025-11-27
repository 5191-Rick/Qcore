using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using System.Security.Claims;

namespace TestingGrounds.DAL.Identity
{
    public class CustomRoleStore: IRoleStore<Role>, IRoleClaimStore<Role>
    {
        private readonly QCoreContext _db;
        public IdentityErrorDescriber ErrorDescriber { get; set; }

        private bool _autoSaveChanges;
        public bool AutoSaveChanges
        {
            get {
                return _autoSaveChanges;
            }
            set { 
                _autoSaveChanges = value; 
            } 
        }
        private bool _disposed;

        public CustomRoleStore(QCoreContext db, IdentityErrorDescriber errorDescriber = null)
        {
            _db = db;

            _autoSaveChanges = true;
            _disposed = false;
            ErrorDescriber = errorDescriber ?? new IdentityErrorDescriber();
        }

        public void Dispose() => _disposed = true;

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        protected async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            if (_autoSaveChanges)
                await _db.SaveChangesAsync(cancellationToken);

        }

        public async Task<IdentityResult> CreateAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            _db.Roles.Add(role);
            await SaveChangesAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            _db.Roles.Attach(role);
            role.ConcurrencyStamp = Guid.NewGuid().ToString();
            _db.Roles.Update(role);

            try
            {
                await SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return IdentityResult.Failed(ErrorDescriber.ConcurrencyFailure());
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            _db.Roles.Remove(role);
            try
            {
                await SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return IdentityResult.Failed(ErrorDescriber.ConcurrencyFailure());
            }
            return IdentityResult.Success;
        }

        public async Task<string> GetRoleIdAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            return role.Id.ToString();
        }

        public async Task<string?> GetRoleNameAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            return role.Name;
        }

        public async Task SetRoleNameAsync(Role role, string? roleName, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            role.Name = roleName;
        }

        public async Task<string?> GetNormalizedRoleNameAsync(Role role, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            return role.NormalizedName;
        }

        public async Task SetNormalizedRoleNameAsync(Role role, string? normalizedName, CancellationToken cancellationToken)
        {
            BasicCheck(role, cancellationToken);

            role.NormalizedName = normalizedName;
        }

        public async Task<Role?> FindByIdAsync(string roleId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);

            return await _db.Roles.SingleOrDefaultAsync(u => u.Id == (int.Parse(roleId)), cancellationToken);
        }

        public async Task<Role?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);

            return await _db.Roles.SingleOrDefaultAsync(u => u.NormalizedName == normalizedRoleName, cancellationToken);
        }

        public async Task<IList<Claim>> GetClaimsAsync(Role role, CancellationToken cancellationToken = default)
        {
            BasicCheck(role, cancellationToken);

            return await _db.RoleClaims.Where(c => c.RoleId == role.Id)
                                       .Select(c => c.ToClaim()).ToListAsync(cancellationToken);
        }

        public async Task AddClaimAsync(Role role, Claim claim, CancellationToken cancellationToken = default)
        {
            if (role == null)
                throw new ArgumentNullException("role");
            if (claim == null)
                throw new ArgumentNullException("claim");

            RoleClaim instance = new RoleClaim();
            //instance.RoleId = role.Id;
            instance.ClaimType = claim.Type;
            instance.ClaimValue = claim.Value;

            _db.RoleClaims.Add(instance);
        }

        public async Task RemoveClaimAsync(Role role, Claim claim, CancellationToken cancellationToken = default)
        {
            if (role == null)
                throw new ArgumentNullException("role");
            if (claim == null)
                throw new ArgumentNullException("claim");

            var claimToRemove = await _db.RoleClaims.SingleOrDefaultAsync(c =>
                c.RoleId == role.Id && c.ClaimValue == claim.Value && c.ClaimType == claim.Type, cancellationToken);
            _db.RoleClaims.Remove(claimToRemove);
        }

        private void BasicCheck(Role role, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);
            ArgumentNullException.ThrowIfNull(role);
        }
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
    }
}
