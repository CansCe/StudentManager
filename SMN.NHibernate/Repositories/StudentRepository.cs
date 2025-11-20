using NHibernate;
using SMN.Common.Dtos;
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
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly ISession _session;
        public StudentRepository(ISession session) : base(session)
        {
            _session = session;
        }
        public async Task<GetSearchObjectDto<Student>> GetStudentListWithClassAsync(int pageNumber, int pageSize, string searchTerm, bool? sort, int? classId = null)
        {
            try
            {
                var query = _session.Query<Student>()
                    .Fetch(s => s.Class)
                    .AsQueryable();

                // Filter by class ID if provided
                if (classId.HasValue && classId.Value > 0)
                {
                    query = query.Where(s => s.Class.Id == classId.Value);
                }

                // Filter by search term
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(s =>
                        s.FullName.Contains(searchTerm) ||
                        s.Id.ToString().Contains(searchTerm) ||
                        s.Address.Contains(searchTerm));
                }

                // Sort if requested
                if (sort.HasValue)
                {
                    query = sort.Value
                        ? query.OrderBy(s => s.FullName)
                        : query.OrderByDescending(s => s.FullName);
                }

                // Get total count (before pagination)
                int totalRecord = await query.CountAsync();

                // Get data by page
                var students = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new GetSearchObjectDto<Student>
                {
                    totalRecord = totalRecord,
                    Data = students
                };
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return new GetSearchObjectDto<Student>(); // Return empty if error
            }
        }

    }
}

