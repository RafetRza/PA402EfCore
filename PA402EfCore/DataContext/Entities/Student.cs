namespace PA402EfCore.DataContext.Entities
{
    internal class Student : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int GroupId {  get; set; }
        public Group? Group { get; set; }
    }
}
