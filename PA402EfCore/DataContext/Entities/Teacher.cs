namespace PA402EfCore.DataContext.Entities
{
    internal class Teacher : BaseEntity
    {
        public string Name { get; set; } = null!;
        public List<TeacherGroup>? TeacherGroups { get; set; } = [];
    }
}
