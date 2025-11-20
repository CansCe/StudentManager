using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Dtos.Teacher
{
    [DataContract]
    public class TeacherDto
    {
        [DataMember(Order = 1)]
        public int Id { get; set; }

        [DataMember(Order = 2)]
        public string FullName { get; set; } = null!;

        [DataMember(Order = 3)]
        public DateTime DateOfBirth { get; set; }
    }
}

