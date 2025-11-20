using SMN.NHibernate.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMN.NHibernate.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ITeacherRepository Teacher { get; }
        IClassRepository Class { get; }
        IStudentRepository Student { get; }

        void BeginTransaction();
        Task CommitAsync();
        Task RollbackAsync();
        Task<int> SaveChangesAsync();
    }
}
