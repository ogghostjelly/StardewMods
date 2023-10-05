using System;
using System.Collections.Generic;


namespace OGJTransactions.Framework
{
    internal class BasicEqualityComparer<T> : IEqualityComparer<T>
    {
        private readonly Func<T, T, bool> Func;

        public BasicEqualityComparer(Func<T, T, bool> func)
        {
            this.Func = func;
        }

        public bool Equals(T x, T y)
        {
            return Func(x, y);
        }

        public int GetHashCode(T obj)
        {
            return obj.GetHashCode();
        }
    }
}