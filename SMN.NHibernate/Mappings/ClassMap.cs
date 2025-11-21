using FluentNHibernate.Mapping;
using SMN.Common.Models;

namespace SMN.NHibernate.Mappings
{
    public class ClassMap : ClassMap<Class>
    {
        public ClassMap()
        {
            Table("class");

            Id(x => x.Id).Column("Id").GeneratedBy.Identity();
            Map(x => x.ClassName).Column("ClassName");
            Map(x => x.Subject).Column("Subject");

            References(x => x.Teacher).Column("TeacherId").Not.Nullable();

            HasMany(x => x.Students)
                .KeyColumn("ClassId")
                .Inverse()
                .Cascade.All().LazyLoad();
        }
    }
}

