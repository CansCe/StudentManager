using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Dtos.Class
{
    [DataContract]
    public class ClassDto
    {
        [DataMember(Order = 1)]
        public int? Id { get; set; }

        [DataMember(Order = 2)]
        public string ClassName { get; set; } = null!;

        [DataMember(Order = 3)]
        public string Subject { get; set; } = null!;

        [DataMember(Order = 4)]
        public int TeacherId { get; set; }

        [DataMember(Order = 5)]
        public string TeacherName { get; set; } = null!;

        [DataMember(Order = 6)]
        public int StudentCount { get; set; }
    }
}

