using System;
using System.Collections.Generic;

namespace LinqExample.DataContext.Entities;

public partial class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<TeachersGroup> TeachersGroups { get; set; } = new List<TeachersGroup>();
}
