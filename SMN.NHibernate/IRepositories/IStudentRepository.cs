using SMN.Common.Dtos;
using SMN.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMN.NHibernate.IRepositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<GetSearchObjectDto<Student>> GetStudentListWithClassAsync(int pageNumber, int pageSize, string searchTerm, bool? sort, int? classId = null);
    }
}

