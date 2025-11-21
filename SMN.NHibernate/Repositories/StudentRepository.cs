using NHibernate;
using NHibernate.Linq;
using SMN.Common.Dtos;
using SMN.Common.Models;
using SMN.NHibernate.IRepositories;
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
                var query = _session.Query<Student>().AsQueryable();

                // Filter by class ID if provided
                if (classId.HasValue && classId.Value > 0)
                {
                    query = query.Where(s => s.ClassId == classId.Value);
                }

                // Filter by search term
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(s =>
                        s.FullName.Contains(searchTerm) ||
                        s.Id.ToString().Contains(searchTerm) ||
                        s.Address.Contains(searchTerm) ||
                        (s.Score.HasValue && s.Score.Value.ToString().Contains(searchTerm)));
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

                // Only load necessary Class fields (Id, ClassName, Subject) - not full object
                var classIds = students.Where(s => s.ClassId.HasValue).Select(s => s.ClassId.Value).Distinct().ToList();
                if (classIds.Any())
                {
                    var classData = await _session.Query<Class>()
                        .Where(c => classIds.Contains(c.Id))
                        .Select(c => new { c.Id, c.ClassName, c.Subject })
                        .ToListAsync();

                    // Set minimal Class objects with only necessary fields
                    foreach (var student in students)
                    {
                        if (student.ClassId.HasValue)
                        {
                            var classInfo = classData.FirstOrDefault(c => c.Id == student.ClassId.Value);
                            if (classInfo != null)
                            {
                                // Create minimal Class object - only load necessary fields
                                student.Class = new Class
                                {
                                    Id = classInfo.Id,
                                    ClassName = classInfo.ClassName,
                                    Subject = classInfo.Subject
                                    // Teacher and Students collections remain null - not loaded
                                };
                            }
                        }
                    }
                }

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

        public async Task<Student?> GetByIdWithClassAsync(int id)
        {
            try
            {
                return await _session.Query<Student>()
                    .Where(s => s.Id == id)
                    .Fetch(s => s.Class)
                    .ThenFetch(c => c.Teacher)
                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error in GetByIdWithClassAsync: {e.Message}");
                return null;
            }
        }

    }
}

