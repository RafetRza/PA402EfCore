using System;
using System.Collections.Generic;
using System.Text;

namespace PA402EfCore.DataContext.Entities
{
    internal class Group : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public List<Student>? Students { get; set; } = [];
        public List<TeacherGroup>? TeacherGroups { get; set; } = [];
    }
}
