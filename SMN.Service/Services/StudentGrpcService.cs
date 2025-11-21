using AutoMapper;
using SMN.Common.Dtos;
using SMN.Common.Dtos.Student;
using SMN.Common.IServices;
using SMN.Common.Models;
using SMN.NHibernate.UnitOfWork;

namespace SMN.Service.Services
{
    public class StudentGrpcService : IStudentGrpcService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentGrpcService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseWrapper<StudentDto>> AddStudentAsync(CreateStudentRequest request)
        {
            var classEntity = await _unitOfWork.Class.GetByIdAsync(request.ClassId);
            if (classEntity == null)
            {
                return new ResponseWrapper<StudentDto>("Class does not exist!", null!);
            }
            Student student = new Student()
            {
                Address = request.Address,
                DateOfBirth = request.DateOfBirth,
                FullName = request.FullName,
                ClassId = request.ClassId,
                Class = classEntity,
                Score = request.Score
            };

            try
            {
                var create = await _unitOfWork.Student.CreateAndReturnAsync(student);
                await _unitOfWork.SaveChangesAsync();
                var createdStudent = create;
                if (createdStudent == null)
                {
                    return new ResponseWrapper<StudentDto>("Failed to add student", null!);
                }

                return new ResponseWrapper<StudentDto>("Student added successfully", _mapper.Map<StudentDto>(createdStudent));
            }
            catch (Exception)
            {
                return new ResponseWrapper<StudentDto>("Failed to add student", null!);
            }
        }

        public async Task<ResponseWrapper<bool>> DeleteStudentAsync(string studentId)
        {
            var student = await _unitOfWork.Student.GetByIdAsync(int.Parse(studentId));
            if (student == null)
            {
                return new ResponseWrapper<bool>("Student does not exist", false);
            }

            await _unitOfWork.Student.DeleteAsync(student.Id);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseWrapper<bool>("Student deleted successfully", true);
        }

        public async Task<ResponseWrapper<PagedResult<StudentDto>>> GetAllStudentsAsync(StudentRequest request)
        {
            var response = await _unitOfWork.Student
                .GetStudentListWithClassAsync(request.PageNumber, request.PageSize, request.SearchTerm ?? string.Empty, request.Sort, request.ClassId);

            int totalCount = response.totalRecord;

            if ((response.Data == null || (response.Data is System.Collections.ICollection coll && coll.Count == 0))
                && totalCount > 0
                && request.PageNumber > 1)
            {
                // Calculate last page: (totalCount + pageSize - 1) / pageSize to avoid off-by-one errors
                int lastPage = totalCount > 0 ? (totalCount + request.PageSize - 1) / request.PageSize : 1;
                if (lastPage < 1) lastPage = 1;

                if (lastPage != request.PageNumber)
                {
                    request.PageNumber = lastPage;
                    response = await _unitOfWork.Student
                        .GetStudentListWithClassAsync(request.PageNumber, request.PageSize, request.SearchTerm ?? string.Empty, request.Sort, request.ClassId);
                }
            }

            if (totalCount == 0)
            {
                var emptyPaged = new PagedResult<StudentDto>
                {
                    Items = new List<StudentDto>(),
                    TotalPages = 0,
                    CurrentPage = 1,
                    PageSize = request.PageSize,
                    TotalCount = 0
                };

                return new ResponseWrapper<PagedResult<StudentDto>>("No students found", emptyPaged);
            }

            var studentDtos = response.Data != null
                ? _mapper.Map<List<StudentDto>>(response.Data)
                : new List<StudentDto>();

            // Calculate total pages: (totalCount + pageSize - 1) / pageSize to avoid off-by-one errors
            int totalPages = totalCount > 0 ? (totalCount + request.PageSize - 1) / request.PageSize : 0;

            var pagedStudentDtos = new PagedResult<StudentDto>
            {
                Items = studentDtos,
                TotalPages = totalPages,
                CurrentPage = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return new ResponseWrapper<PagedResult<StudentDto>>("Students retrieved successfully", pagedStudentDtos);
        }

        public async Task<ResponseWrapper<StudentDto?>> GetStudentByIdAsync(string studentId)
        {
            var student = await _unitOfWork.Student.GetByIdWithClassAsync(int.Parse(studentId));
            if (student == null)
            {
                return new ResponseWrapper<StudentDto?>("Student does not exist", null!);
            }

            var studentDto = _mapper.Map<StudentDto>(student);
            return new ResponseWrapper<StudentDto?>("Student retrieved successfully", studentDto);
        }

        public async Task<ResponseWrapper<StudentDto>> UpdateStudentAsync(UpdateStudentRequest request)
        {
            var student = await _unitOfWork.Student.GetByIdAsync(request.Id);

            if (student == null)
            {
                return new ResponseWrapper<StudentDto>("Student does not exist", null!);
            }

            var classEntity = await _unitOfWork.Class.GetByIdAsync(request.ClassId);
            if (classEntity == null)
            {
                return new ResponseWrapper<StudentDto>("Class does not exist!", null!);
            }

            student.FullName = request.FullName;
            student.DateOfBirth = request.DateOfBirth;
            student.Address = request.Address;
            student.ClassId = request.ClassId;
            student.Class = classEntity;
            student.Score = request.Score;

            await _unitOfWork.Student.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync();
            var studentDto = _mapper.Map<StudentDto>(student);

            return new ResponseWrapper<StudentDto>("Student updated successfully", studentDto);
        }
    }
}

