using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Invoicing.Common
{
    public class OrderSpecification<TEntity, TKey> : IOrderSpecification<TEntity, TKey>
    {
        public bool SortDescending { get; } = false;

        public Expression<Func<TEntity, TKey>> SortBy { get; }

        public OrderSpecification(Expression<Func<TEntity, TKey>> sortBy)
        {
            SortBy = sortBy;
        }

        public OrderSpecification(Expression<Func<TEntity, TKey>> sortBy, bool sortDescending)
        {
            SortBy = sortBy;
            SortDescending = sortDescending;
        }
		public static IOrderSpecification<TEntity, object> Build(string propertyName, bool descending)
		{
			var param = Expression.Parameter(typeof(TEntity), "x");
			var property = Expression.PropertyOrField(param, propertyName);
			var converted = Expression.Convert(property, typeof(object));
			var lambda = Expression.Lambda<Func<TEntity, object>>(converted, param);

			return new OrderSpecification<TEntity, object>(lambda, descending);
		}
	}
}
