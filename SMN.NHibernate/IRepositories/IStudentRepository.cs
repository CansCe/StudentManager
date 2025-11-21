using SMN.Common.Dtos;
using SMN.Common.Models;

namespace SMN.NHibernate.IRepositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<GetSearchObjectDto<Student>> GetStudentListWithClassAsync(int pageNumber, int pageSize, string searchTerm, bool? sort, int? classId = null);
        Task<Student?> GetByIdWithClassAsync(int id);
    }
}

