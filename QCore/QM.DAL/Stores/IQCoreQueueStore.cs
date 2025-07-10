using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.DAL.Misc;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.Helper;

namespace QCore.QM.DAL.Interface
{
    /// <summary>
    /// Provides an abstraction for a store which manages user accounts.
    /// </summary>
    /// <typeparam name="TQueue">The type encapsulating a queue.</typeparam>
    public interface IQCoreQueueStore<TQueue, TKey> : IDisposable where TQueue : class
    {
        /// <summary>
        /// Gets the queue identifier for the specified <paramref name="queue"/>.
        /// </summary>
        /// <param name="queue">The queue whose identifier should be retrieved.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation, containing the identifier for the specified <paramref name="queue"/>.</returns>
        Task<string> GetQueueIdAsync(TQueue queue, CancellationToken cancellationToken);

        /// <summary>
        /// Gets the queue number for the specified <paramref name="queue"/>.
        /// </summary>
        /// <param name="user">The queue whose number should be retrieved.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation, containing the name for the specified <paramref name="user"/>.</returns>
        Task<string?> GetQueueNumberAsync(TQueue queue, CancellationToken cancellationToken);

        /// <summary>
        /// Sets the given <paramref name="userName" /> for the specified <paramref name="user"/>.
        /// </summary>
        /// <param name="queue">The queue whose queue number should be set.</param>
        /// <param name="queueNumber">The queue name to set.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation.</returns>
        //Task SetQueueNumberAsync(TQueue queue, string? queueNumber, CancellationToken cancellationToken);

        /// <summary>
        /// Creates the specified <paramref name="queue"/> in the queue store.
        /// </summary>
        /// <param name="queue">The queue to create.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation, containing the <see cref="QCoreResult"/> of the creation operation.</returns>
        Task<QCoreResult> CreateAsync(TQueue queue, CancellationToken cancellationToken);

        /// <summary>
        /// Updates the specified <paramref name="user"/> in the user store.
        /// </summary>
        /// <param name="user">The user to update.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation, containing the <see cref="QCoreResult"/> of the update operation.</returns>
        Task<QCoreResult> UpdateAsync(TQueue queue, CancellationToken cancellationToken);

        /// <summary>
        /// Deletes the specified <paramref name="queue"/> from the queue store.
        /// </summary>
        /// <param name="queue">The queue to delete.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>The <see cref="Task"/> that represents the asynchronous operation, containing the <see cref="QCoreResult"/> of the delete operation.</returns>
        Task<QCoreResult> DeleteAsync(TQueue queue, CancellationToken cancellationToken);

        /// <summary>
        /// Finds and returns a user, if any, who has the specified <paramref name="userId"/>.
        /// </summary>
        /// <param name="userId">The user ID to search for.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> used to propagate notifications that the operation should be canceled.</param>
        /// <returns>
        /// The <see cref="Task"/> that represents the asynchronous operation, containing the user matching the specified <paramref name="userId"/> if it exists.
        /// </returns>
        Task<TQueue?> FindByIdAsync(TKey queueId, CancellationToken cancellationToken);
    }
}
