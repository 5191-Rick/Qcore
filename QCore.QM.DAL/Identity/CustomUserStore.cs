using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QCore.QM.Database;
using System.Security.Claims;

namespace TestingGrounds.DAL.Identity
{
    public class CustomUserStore : IUserStore<User>, IUserPasswordStore<User>, IUserEmailStore<User>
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

        public CustomUserStore(QCoreContext db, IdentityErrorDescriber errorDescriber = null)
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

        public async Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            _db.Add(user);

            await SaveChangesAsync(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            _db.Update(user);

            await SaveChangesAsync(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            //_db.Remove(user);
            if (user.IsDeleted)
                throw new ArgumentException("User is already deleted", nameof(user));

            user.IsDeleted = true;
            _db.Update(user);

            await SaveChangesAsync(cancellationToken);

            return IdentityResult.Success;
        }

        public async Task<User?> FindByIdAsync(string id, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _db.Users.SingleOrDefaultAsync(u => u.Id == int.Parse(id) && !u.IsDeleted, cancellationToken);
        }

        public async Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.Id.ToString();
        }

        public async Task<string?> GetUserNameAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.UserName;
        }


        public async Task SetUserNameAsync(User user, string? userName, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            user.UserName = userName;
            user.NormalizedUserName = Normalize(userName);

            return;
        }

        public async Task<User?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);

            return await _db.Users
                           .SingleOrDefaultAsync(p => p.NormalizedUserName == normalizedUserName && !p.IsDeleted, cancellationToken);
        }


        public async Task<string?> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.NormalizedUserName;
        }

        public async Task SetNormalizedUserNameAsync(User user, string? normalizedName, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            user.NormalizedUserName = normalizedName;
            return;
        }

        public async Task<string?> GetPasswordHashAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.PasswordHash;
        }

        public async Task<bool> HasPasswordAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return !string.IsNullOrWhiteSpace(user.PasswordHash);
        }


        public async Task SetPasswordHashAsync(User user, string? passwordHash, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            user.PasswordHash = passwordHash;

            return;
        }

        public async Task SetEmailAsync(User user, string? email, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            user.Email = email;
        }

        public async Task<string?> GetEmailAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.Email;
        }

        public async Task<bool> GetEmailConfirmedAsync(User user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task SetEmailConfirmedAsync(User user, bool confirmed, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);

            return await _db.Users
                           .SingleOrDefaultAsync(p => p.NormalizedEmail == normalizedEmail && !p.IsDeleted, cancellationToken);
        }

        public async Task<string?> GetNormalizedEmailAsync(User user, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            return user.NormalizedEmail;
        }

        public async Task SetNormalizedEmailAsync(User user, string? normalizedEmail, CancellationToken cancellationToken)
        {
            BasicCheck(user, cancellationToken);

            user.NormalizedEmail = normalizedEmail;
        }

        private void BasicCheck(User user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);
            ArgumentNullException.ThrowIfNull(user);
        }


        private string Normalize(string value)
        {
            return value.ToUpperInvariant();
        }

#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
    }
}
