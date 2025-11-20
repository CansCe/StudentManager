using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMN.Common.Models
{
    public class Teacher
    {
        public virtual int Id { get; set; }
        public virtual string FullName { get; set; } = null!;
        public virtual DateTime DateOfBirth { get; set; }
        public virtual ICollection<Class> Classes { get; set; } = null!;
    }
}

