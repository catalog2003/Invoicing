using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Invoicing.Common
{
    public interface IRepository<TEntity, TModel>
        where TEntity : class
        where TModel : class
    {
        IEnumerable<TModel> List<TKey>(ISpecification<TEntity> spec, PaginationSpecification pageSpec, DbContext context);
    }
}
