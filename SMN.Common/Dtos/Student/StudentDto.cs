using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Dtos.Student
{
    [DataContract]
    public class StudentDto
    {
        [DataMember(Order = 1)]
        public int RowNumber { get; set; }
        [DataMember(Order = 2)] 
        public int Id { get; set; }
        [DataMember(Order = 3)] 
        public string FullName { get; set; } = null!;
        [DataMember(Order = 4)] 
        public DateTime DateOfBirth { get; set; }
        [DataMember(Order = 5)] 
        public string Address { get; set; } = null!;
        [DataMember(Order = 6)]
        public int ClassId { get; set; }
        [DataMember(Order = 7)]
        public string ClassName { get; set; } = null!;
        [DataMember(Order = 8)] 
        public string Subject { get; set; } = null!;
    }
}

