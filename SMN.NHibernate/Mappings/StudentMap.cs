using FluentNHibernate.Conventions.Inspections;
using FluentNHibernate.Mapping;
using SMN.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMN.NHibernate.Mappings
{
    public class StudentMap : ClassMap<Student>
    {
        public StudentMap()
        {
            Table("student");

            Id(x => x.Id).Column("Id").GeneratedBy.Identity();
            Map(x => x.FullName).Column("FullName");
            Map(x => x.DateOfBirth).Column("DateOfBirth");
            Map(x => x.Address).Column("Address");

            References(x => x.Class).Column("ClassId").Not.Nullable();
        }
    }
}

