using FluentNHibernate.Mapping;
using SMN.Common.Models;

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
            Map(x => x.Score).Column("Score").Nullable();

            References(x => x.Class).Column("ClassId").Not.Nullable().LazyLoad();
        }
    }
}

