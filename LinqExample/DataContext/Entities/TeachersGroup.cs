using System;
using System.Collections.Generic;

namespace LinqExample.DataContext.Entities;

public partial class TeachersGroup
{
    public int Id { get; set; }

    public int GroupId { get; set; }

    public int TeacherId { get; set; }

    public virtual Group Group { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
