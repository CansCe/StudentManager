using NHibernate.Linq;
using SMN.Common.Models;
using SMN.NHibernate.IRepositories;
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

        public async Task<Teacher?> GetByIdWithClassesAndStudentsAsync(int id)
        {
            try
            {
                var teacher = await _session.Query<Teacher>()
                    .Where(t => t.Id == id)
                    .FetchMany(t => t.Classes)
                    .ThenFetchMany(c => c.Students)
                    .FirstOrDefaultAsync();

                return teacher;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error in GetByIdWithClassesAndStudentsAsync: {e.Message}");
                return null;
            }
        }
    }
}

