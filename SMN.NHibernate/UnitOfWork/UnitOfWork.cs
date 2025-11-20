using NHibernate;
using SMN.NHibernate.IRepositories;
using SMN.NHibernate.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISession = NHibernate.ISession;

namespace SMN.NHibernate.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ISession _session;
        private ITransaction? _transaction;

        private ITeacherRepository? _teacherRepository;
        private IClassRepository? _classRepository;
        private IStudentRepository? _studentRepository;

        public UnitOfWork(ISession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
        }

        public ITeacherRepository Teacher => _teacherRepository ??= new TeacherRepository(_session);
        public IClassRepository Class => _classRepository ??= new ClassRepository(_session);
        public IStudentRepository Student => _studentRepository ??= new StudentRepository(_session);

        public void BeginTransaction()
        {
            _transaction = _session.BeginTransaction();
        }

        public async Task CommitAsync()
        {
            if (_transaction != null && _transaction.IsActive)
                await _transaction.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null && _transaction.IsActive)
                await _transaction.RollbackAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                await _session.FlushAsync();
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _session.Dispose();
        }
    }
}
