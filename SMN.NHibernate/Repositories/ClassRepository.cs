using NHibernate;
using SMN.Common.Models;
using SMN.NHibernate.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NHibernate.Linq;
using ISession = NHibernate.ISession;

namespace SMN.NHibernate.Repositories
{
    public class ClassRepository : GenericRepository<Class>, IClassRepository
    {
        private readonly ISession _session;
        public ClassRepository(ISession session) : base(session)
        {
            _session = session;
        }

        public async Task<IEnumerable<Class>> GetAllWithRelationsAsync()
        {
            return await _session.Query<Class>()
                .Fetch(c => c.Teacher)
                .Fetch(c => c.Students)
                .ToListAsync();
        }
    }
}

