using SMN.Common.Dtos;
using SMN.Common.Dtos.Class;
using System.ServiceModel;

namespace SMN.Common.IServices
{
    [ServiceContract]
    public interface IClassGrpcService
    {
        [OperationContract]
        Task<ResponseWrapper<List<ClassDto>>> GetAllClassesAsync();
    }
}

