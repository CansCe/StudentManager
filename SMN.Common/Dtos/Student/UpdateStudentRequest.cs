using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SMN.Common.Dtos.Student
{
    [DataContract]
    public class UpdateStudentRequest
    {
        [DataMember(Order = 1)]
        public int Id { get; set; }

        [DataMember(Order = 2)]
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        [DataMember(Order = 3)]
        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date of birth.")]
        public DateTime DateOfBirth { get; set; }

        [DataMember(Order = 4)]
        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; } = null!;

        [DataMember(Order = 5)]
        [Required(ErrorMessage = "Class ID is required.")]
        public int? ClassId { get; set; }

        [DataMember(Order = 6)]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100.")]
        public decimal? Score { get; set; }
    }
}

