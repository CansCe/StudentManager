using SMN.NHibernate.IRepositories;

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
