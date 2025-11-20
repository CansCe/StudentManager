using SMN.Common.Dtos;
using SMN.Common.Dtos.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.IServices
{
    [ServiceContract]
    public interface IClassGrpcService
    {
        [OperationContract]
        Task<ResponseWrapper<List<ClassDto>>> GetAllClassesAsync();
    }
}

