using SMN.Common.Models;

namespace SMN.NHibernate.IRepositories
{
    public interface IClassRepository : IGenericRepository<Class>
    {
        Task<IEnumerable<Class>> GetAllWithRelationsAsync();
    }
}

