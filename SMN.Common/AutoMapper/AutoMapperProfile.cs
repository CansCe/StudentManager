using AutoMapper;
using SMN.Common.Dtos.Class;
using SMN.Common.Dtos.Student;
using SMN.Common.Dtos.Teacher;
using SMN.Common.Models;

namespace SMN.Common.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Student, StudentDto>()
                                .ForMember(dest => dest.ClassId, opt => opt.MapFrom(src => src.Class.Id))
                                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.ClassName))
                                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Class.Subject));

            CreateMap<StudentDto, Student>()
                    .ForMember(dest => dest.Class, opt => opt.Ignore());

            CreateMap<Class, ClassDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher != null ? src.Teacher.FullName : string.Empty))
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.Students != null ? src.Students.Count : 0));

            CreateMap<Teacher, TeacherDto>().ReverseMap();
        }
    }
}
