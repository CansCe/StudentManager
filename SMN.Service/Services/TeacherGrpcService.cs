using AutoMapper;
using SMN.Common.Dtos.Teacher;
using SMN.Common.IServices;
using SMN.NHibernate.UnitOfWork;

namespace SMN.Service.Services
{
   public class TeacherGrpcService : ITeacherGrpcService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TeacherGrpcService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TeacherDto>> GetAllTeachersAsync()
        {
            var teachers = await _unitOfWork.Teacher.GetAllAsync();

            var teacherDtos = _mapper.Map<List<TeacherDto>>(teachers);

            return new List<TeacherDto>(teacherDtos);
        }

        public async Task<List<StudentStatisticsDto>> GetTeacherStatisticsAsync(string teacherId)
        {
            var query = await _unitOfWork.Teacher.GetByIdAsync(int.Parse(teacherId));
            var countClassOfTeacher = query.Classes.Count();
            var chartTeacher = new List<StudentStatisticsDto>();
            if (countClassOfTeacher > 0)
            {
                foreach (var item in query.Classes)
                {
                    StudentStatisticsDto chartDto = new StudentStatisticsDto()
                    {
                        TeacherId = item.TeacherId,
                        ClassName = item.ClassName,
                        StudentCount = item.Students.Count(),
                    };
                    chartTeacher.Add(chartDto);
                }
            }
            return chartTeacher;
        }

    }
}

