using SMN.Common.Dtos.Teacher;
using System.ServiceModel;

namespace SMN.Common.IServices
{
    [ServiceContract]
    public interface ITeacherGrpcService
    {
        [OperationContract]
        Task<List<TeacherDto>> GetAllTeachersAsync();

        [OperationContract]
        Task<List<StudentStatisticsDto>> GetTeacherStatisticsAsync(string teacherId);
    }
}

