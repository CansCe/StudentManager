using FluentNHibernate.Mapping;
using SMN.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMN.NHibernate.Mappings
{
    public class TeacherMap : ClassMap<Teacher>
    {
        public TeacherMap()
        {
            Table("teacher");

            Id(x => x.Id).Column("Id").GeneratedBy.Identity();
            Map(x => x.FullName).Column("FullName");
            Map(x => x.DateOfBirth).Column("DateOfBirth");
            HasMany(x => x.Classes).KeyColumn("TeacherId").Inverse().Cascade.All();
        }
    }
}

