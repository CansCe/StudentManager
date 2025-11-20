using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Dtos.Teacher
{
    [DataContract]
    public class StudentStatisticsDto
    {
        [DataMember(Order = 1)]
        public int TeacherId { get; set; }

        [DataMember(Order = 2)]
        public string ClassName { get; set; } = string.Empty;

        [DataMember(Order = 3)]
        public int StudentCount { get; set; }
    }
}

