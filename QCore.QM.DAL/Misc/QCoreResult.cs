using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.DAL.Misc
{
    public class QCoreResult
    {
        private static readonly QCoreResult _success = new QCoreResult { Succeeded = true };
        private readonly List<QCoreError> _errors = new List<QCoreError>();

        /// <summary>
        /// Flag indicating whether if the operation succeeded or not.
        /// </summary>
        /// <value>True if the operation succeeded, otherwise false.</value>
        public bool Succeeded { get; protected set; }

        /// <summary>
        /// An <see cref="IEnumerable{T}"/> of <see cref="QCoreError"/> instances containing errors
        /// that occurred during the qcore operation.
        /// </summary>
        /// <value>An <see cref="IEnumerable{T}"/> of <see cref="QCoreError"/> instances.</value>
        public IEnumerable<QCoreError> Errors => _errors;

        /// <summary>
        /// Returns an <see cref="QCoreResult"/> indicating a successful qcore operation.
        /// </summary>
        /// <returns>An <see cref="QCoreResult"/> indicating a successful qcore.</returns>
        public static QCoreResult Success => _success;

        /// <summary>
        /// Creates an <see cref="QCoreResult"/> indicating a failed qcore operation, with a list of <paramref name="errors"/> if applicable.
        /// </summary>
        /// <param name="errors">An optional array of <see cref="QCoreError"/>s which caused the operation to fail.</param>
        /// <returns>An <see cref="QCoreResult"/> indicating a failed qcore operation, with a list of <paramref name="errors"/> if applicable.</returns>
        public static QCoreResult Failed(params QCoreError[] errors)
        {
            var result = new QCoreResult { Succeeded = false };
            if (errors != null)
            {
                result._errors.AddRange(errors);
            }
            return result;
        }

        internal static QCoreResult Failed(List<QCoreError>? errors)
        {
            var result = new QCoreResult { Succeeded = false };
            if (errors != null)
            {
                result._errors.AddRange(errors);
            }
            return result;
        }

        /// <summary>
        /// Converts the value of the current <see cref="QCoreResult"/> object to its equivalent string representation.
        /// </summary>
        /// <returns>A string representation of the current <see cref="QCoreResult"/> object.</returns>
        /// <remarks>
        /// If the operation was successful the ToString() will return "Succeeded" otherwise it returned
        /// "Failed : " followed by a comma delimited list of error codes from its <see cref="Errors"/> collection, if any.
        /// </remarks>
        public override string ToString()
        {
            return Succeeded ?
                   "Succeeded" :
                   string.Format(CultureInfo.InvariantCulture, "{0} : {1}", "Failed", string.Join(",", Errors.Select(x => x.Code).ToList()));
        }
    }
}
