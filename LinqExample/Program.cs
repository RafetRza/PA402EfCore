namespace LinqExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var groups = new List<Group>
            {
                new Group(1, "PA402", new List<Student>
                {
                    new Student(1, "Alice"),
                    new Student(2, "Bob")
                }),
                new Group(2, "DA301", new List<Student>
                {
                    new Student(3, "Charlie"),
                    new Student(4, "David")
                })
            };

            //var allStudents = groups.SelectMany(x => x.Students);

            //foreach (var student in allStudents)
            //{
            //    Console.WriteLine($"{student.Id} {student.Name}");
            //}

            //var studentsWithGroupName = groups.SelectMany(
            //    group => group.Students,
            //    (group, student) => new
            //    {
            //        GroupName = group.Name,
            //        StudentName = student.Name
            //    });

            //Console.WriteLine();
            //foreach (var item in studentsWithGroupName)
            //{
            //    Console.WriteLine($"{item.GroupName} - {item.StudentName}");
            //}

            var index = groups.FindIndex(x => x.Id == 2);
        }

        class Group
        {
            public Group(int id, string name, List<Student> students)
            {
                Id = id;
                Name = name;
                Students = students;
            }

            public int Id { get; set; }
            public string Name { get; set; }
            public List<Student> Students { get; set; }
        }

        class Student
        {
            public Student(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
