using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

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
    }
}

