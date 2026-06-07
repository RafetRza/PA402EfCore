namespace PA402EfCore.DataContext.Entities
{
    internal class TeacherGroup : BaseEntity
    {
        public int GroupId { get; set; }
        public Group? Group { get; set; }
        public int TeacherId {  get; set; }
        public Teacher? Teacher { get; set; }
    }
}
