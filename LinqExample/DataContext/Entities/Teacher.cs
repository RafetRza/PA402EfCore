using System;
using System.Collections.Generic;

namespace LinqExample.DataContext.Entities;

public partial class Teacher
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TeachersGroup> TeachersGroups { get; set; } = new List<TeachersGroup>();
}
