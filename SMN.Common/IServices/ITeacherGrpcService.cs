using SMN.Common.Dtos.Teacher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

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

