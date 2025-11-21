using SMN.Common.Dtos;
using SMN.Common.Dtos.Student;
using System.ServiceModel;

namespace SMN.Common.IServices
{
    [ServiceContract]
    public interface IStudentGrpcService
    {
        [OperationContract]
        Task<ResponseWrapper<PagedResult<StudentDto>>> GetAllStudentsAsync(StudentRequest request);

        [OperationContract]
        Task<ResponseWrapper<StudentDto>> AddStudentAsync(CreateStudentRequest request);

        [OperationContract]
        Task<ResponseWrapper<StudentDto>> UpdateStudentAsync(UpdateStudentRequest request);

        [OperationContract]
        Task<ResponseWrapper<bool>> DeleteStudentAsync(string studentId);

        [OperationContract]
        Task<ResponseWrapper<StudentDto?>> GetStudentByIdAsync(string studentId);
    }
}

