using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseRelationships.Entities
{
    /// <summary>
    /// Provides a mechanism for comparing <see cref="Book"/> objects for equality based on their <see cref="Book.Id"/>
    /// values.
    /// </summary>
    /// <remarks>This comparer is designed to determine equality between <see cref="Book"/> instances by
    /// comparing their <see cref="Book.Id"/> properties. It can be used in collections or algorithms that require
    /// distinct elements, such as LINQ's <c>Distinct</c> method.</remarks>
    public class BookDistinctComparer : IEqualityComparer<Book>
    {
        /// <summary>
        /// Determines whether two <see cref="Book"/> instances are equal based on their <see cref="Book.Id"/> values.
        /// </summary>
        /// <param name="x">The first <see cref="Book"/> instance to compare. Can be <see langword="null"/>.</param>
        /// <param name="y">The second <see cref="Book"/> instance to compare. Can be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if the <see cref="Book.Id"/> values of both instances are equal; otherwise, <see
        /// langword="false"/>. Returns <see langword="false"/> if either instance is <see langword="null"/>.</returns>
        public bool Equals(Book? x, Book? y)
        {
            return x?.Id == y?.Id;
        }

        /// <summary>
        /// Returns a hash code for the specified <see cref="Book"/> object.
        /// </summary>
        /// <param name="obj">The <see cref="Book"/> object for which to compute the hash code.</param>
        /// <returns>An integer hash code representing the <see cref="Book"/> object.</returns>
        public int GetHashCode(Book obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
