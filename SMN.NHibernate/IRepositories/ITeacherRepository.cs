using SMN.Common.Models;

namespace SMN.NHibernate.IRepositories
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        Task<Teacher?> GetByIdWithClassesAndStudentsAsync(int id);
    }
}

