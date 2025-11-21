namespace SMN.Common.Models
{
    public class Class
    {
        public virtual int Id { get; set; }
        public virtual string ClassName { get; set; } = null!;
        public virtual string Subject { get; set; } = null!;
        public virtual int TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; } = null!;

        public virtual ICollection<Student> Students { get; set; } = null!;
    }
}

