namespace SMN.Common.Models
{
    public class Student
    {
        public virtual int Id { get; set; }
        public virtual string FullName { get; set; } = null!;
        public virtual DateTime DateOfBirth { get; set; }
        public virtual string Address { get; set; } = null!;
        public virtual int? ClassId { get; set; }
        public virtual Class Class { get; set; } = null!;
        public virtual decimal? Score { get; set; }
    }
}

