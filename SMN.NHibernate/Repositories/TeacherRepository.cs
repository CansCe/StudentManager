using NHibernate;
using SMN.Common.Models;
using SMN.NHibernate.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISession = NHibernate.ISession;

namespace SMN.NHibernate.Repositories
{
    public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
    {
        private readonly ISession _session;
        public TeacherRepository(ISession session) : base(session)
        {
            _session = session;
        }
    }
}

