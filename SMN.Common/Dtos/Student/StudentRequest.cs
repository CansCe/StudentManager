using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Dtos.Student
{
    [DataContract]
    public class StudentRequest
    {
        [DataMember(Order = 1)]
        public int PageNumber { get; set; }

        [DataMember(Order = 2)]
        public int PageSize { get; set; }

        [DataMember(Order = 3)]
        public string? SearchTerm { get; set; }

        [DataMember(Order = 4)]
        public bool? Sort { get; set; }
        
        [DataMember(Order = 5)]
        public int? ClassId { get; set; }
    }
}

