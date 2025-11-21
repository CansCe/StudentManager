using System.Runtime.Serialization;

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

