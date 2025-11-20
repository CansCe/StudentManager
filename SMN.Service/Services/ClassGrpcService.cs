using AutoMapper;
using SMN.Common.Dtos;
using SMN.Common.Dtos.Class;
using SMN.Common.IServices;
using SMN.NHibernate.UnitOfWork;

namespace SMN.Service.Services
{
    public class ClassGrpcService : IClassGrpcService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ClassGrpcService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseWrapper<List<ClassDto>>> GetAllClassesAsync()
        {
            try
            {
                var classes = await _unitOfWork.Class.GetAllWithRelationsAsync();

                var classDtos = _mapper.Map<List<ClassDto>>(classes);

                return new ResponseWrapper<List<ClassDto>>("Classes retrieved successfully", classDtos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllClassesAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }
    }
}

