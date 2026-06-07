using Microsoft.EntityFrameworkCore;
using PA402EfCore.DataContext;
using PA402EfCore.DataContext.Entities;

namespace PA402EfCore
{
    internal class Program
    {
        private static AppDbContext _appDbContext = new AppDbContext();
        static void Main(string[] args)
        {
            //var appDbContext = new AppDbContext();
            #region
            //var group = new Group
            //{
            //    Name = "PA402",
            //    Subject = "AI based education"
            //};

            //appDbContext.Groups.Add(group);

            //var student = new Student
            //{
            //    Name = "Emil",
            //    GroupId = 1
            //};

            //appDbContext.Students.Add(student);

            //var teacher = new Teacher
            //{
            //    Name = "Kamran"
            //};
            //appDbContext.Teachers.Add(teacher);

            //var teacherGroup = new TeacherGroup
            //{
            //    TeacherId = 1,
            //    GroupId = 1
            //};
            //appDbContext.TeachersGroup.Add(teacherGroup);

            //var groups = appDbContext.Groups.ToList();
            //foreach (var group in groups)
            //{
            //    Console.WriteLine($"{group.Id} {group.Name} {group.Subject}");
            //}
            //var groups = appDbContext.Groups.ToList();
            //select students.name, groups.name from students join groups on students.groupid=groups.id
            //var students = appDbContext.Students.Include(x => x.Group).ToList();
            //foreach (var student in students)
            //{
            //    Console.WriteLine($"{student.Id} {student.Name} {student.Group?.Name}");
            //}

            //var teachers = appDbContext
            //    .Teachers
            //    .Include(x => x.TeacherGroups!)
            //    .ThenInclude(x => x.Group)
            //    .ToList();

            //foreach (var teacher in teachers)
            //{
            //    Console.WriteLine($"{teacher.Id} {teacher.Name}");

            //    foreach (var item in teacher.TeacherGroups ?? [])
            //    {
            //        Console.WriteLine(item.Group?.Name + " - ");
            //    }
            //}

            //var teacher1 = new Teacher
            //{
            //    Name = "Elvin",
            //    TeacherGroups = new List<TeacherGroup>
            //    {
            //        new TeacherGroup
            //        {
            //            GroupId = 2
            //        }
            //    }
            //};

            //appDbContext.Teachers.Add(teacher1);

            //var group2 = appDbContext.Groups
            //    .AsNoTracking()
            //    .FirstOrDefault(x=>x.Id == 2);
            //group2?.Name = "DA301";

            //var group3 = new Group { Name = "Test2", Subject = "Test2" };
            //var addedGroup = appDbContext.Groups.Add(group3);
            //appDbContext.SaveChanges();
            //Console.WriteLine(addedGroup.Entity.Id);
            #endregion

            while (true)
            {
                CommonMenu();

                string entityMenuId = Console.ReadLine()!;

                while (true)
                {
                    PrintEntityMenu(entityMenuId);
                    var entityMenuCommandId = Console.ReadLine()!;

                    if (entityMenuCommandId == "5")
                    {
                        break;
                    }
                    else
                    {
                        DoIt(entityMenuId, entityMenuCommandId);
                    }
                }
            }
           
        }
        static void CommonMenu()
        {
            Console.WriteLine("1. Group");
            Console.WriteLine("2. Student");
            Console.WriteLine("3. Teacher");
        }
        static void PrintEntityMenu(string entityMenuId)
        {
            var entityMenuName = entityMenuId == "1" 
                ? "Group" : entityMenuId == "2" 
                ? "Student" : "Teacher";

            Console.WriteLine($"1. {entityMenuName} - add");
            Console.WriteLine($"2. {entityMenuName} - show");
            Console.WriteLine($"3. {entityMenuName} - update");
            Console.WriteLine($"4. {entityMenuName} - remove");
            Console.WriteLine($"5. exit");
        }

        static void DoIt(string entityMenuId, string entityCommandId)
        {
            if (entityMenuId == "1")
            {
                if (entityCommandId == "1")
                    AddGroup();
                else if (entityCommandId == "2")
                    ShowGroup(true);
                else if (entityCommandId == "3")
                    UpdateGroup();
                else if (entityCommandId == "4")
                    RemoveGroup();
            }
            else if (entityMenuId == "2")
            {
                if (entityCommandId == "1")
                    AddStudent();
                else if (entityCommandId == "2")
                    ShowStudent();
                else if (entityCommandId == "3")
                    UpdateStudent();
                else if (entityCommandId == "4")
                    RemoveStudent();
            }
            else if (entityMenuId == "3")
            {
                if (entityCommandId == "1")
                    AddTeacher();
                else if (entityCommandId == "2")
                    ShowTeacher();
                else if (entityCommandId == "3")
                    UpdateTeacher();
                else if (entityCommandId == "4")
                    RemoveTeacher();
            }
        }

        static void AddGroup()
        {
            Console.Write("Group name:");
            var name= Console.ReadLine()!;
            Console.Write("Group subject:");
            var subject = Console.ReadLine()!;

            var group = new Group
            {
                Name = name,
                Subject = subject
            };

            _appDbContext.Add(group);
            _appDbContext.SaveChangesAsync();
        }

        static void ShowGroup(bool includeStudents = false)
        {
            var groups = new List<Group>();
            if (includeStudents)
                groups = _appDbContext.Groups.AsNoTracking().Include(x => x.Students).ToList();
            else
                groups = _appDbContext.Groups.AsNoTracking().ToList();

            Console.WriteLine($"{"Id",-4}{"Name",-10}Subject");

            foreach (var item in groups)
            {
                Console.WriteLine($"{item.Id,-4}{item.Name,-10}{item.Subject}");

                foreach (var item1 in item.Students ?? [])
                {
                    Console.WriteLine(item1.Name);
                }
                Console.WriteLine(new String('-', 30));
            }
        }

        static void ShowStudent()
        {
            var students = _appDbContext.Students
                .AsNoTracking()
                .Include(x => x.Group)
                .ToList();

            Console.WriteLine($"{"Id",-4}{"Name",-10}{"Group"}");

            foreach (var item in students)
            {
                Console.WriteLine($"{item.Id,-4}{item.Name,-10}{item.Group?.Name}");
                Console.WriteLine(new string('-', 30));
            }
        }

        static void AddStudent()
        {
            Console.Write("Student name:");
            var name = Console.ReadLine()!;
            ShowGroup();
            Console.Write("Group id:");
            var groupId = int.Parse(Console.ReadLine()!);

            var student = new Student
            {
                Name = name,
                GroupId = groupId
            };

            _appDbContext.Students.Add(student);
            _appDbContext.SaveChanges();
        }

        static void RemoveStudent()
        {
            ShowStudent();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var student = _appDbContext.Students.Find(id);

            if (student == null)
            {
                Console.WriteLine("Not found");
            }
            else
            {
                _appDbContext.Students.Remove(student);
                _appDbContext.SaveChanges();
                Console.WriteLine("Removed");
            }
        }

        static void UpdateStudent()
        {
            ShowStudent();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var student = _appDbContext.Students.Find(id);

            if (student == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            Console.WriteLine($"Name:({student.Name})");
            var name = Console.ReadLine();
            ShowGroup();
            Console.WriteLine($"GroupId:({student.GroupId})");
            var groupIdText = Console.ReadLine();

            name = string.IsNullOrEmpty(name) ? student.Name : name;
            groupIdText = string.IsNullOrEmpty(groupIdText) ? student.GroupId.ToString() : groupIdText;

            student.Name = name;
            student.GroupId = int.Parse(groupIdText);
            _appDbContext.SaveChanges();
        }

        static void ShowTeacher()
        {
            var teachers = _appDbContext.Teachers
                .AsNoTracking()
                .Include(x => x.TeacherGroups)!
                .ThenInclude(x => x.Group)
                .ToList();

            Console.WriteLine($"{"Id",-4}{"Name",-10}{"Groups"}");

            foreach (var item in teachers)
            {
                Console.Write($"{item.Id,-4}{item.Name,-10}");

                foreach (var teacherGroup in item.TeacherGroups ?? [])
                {
                    Console.Write($" {teacherGroup.Group?.Name}");
                }

                Console.WriteLine();
                Console.WriteLine(new string('-', 30));
            }
        }

        static void AddTeacher()
        {
            Console.Write("Teacher name:");
            var name = Console.ReadLine()!;
            ShowGroup();
            Console.Write("Group ids (comma separated):");
            var groupIdsText = Console.ReadLine()!;
            var groupIds = groupIdsText
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x=>int.Parse(x))
                .ToList();

            var teacher = new Teacher
            {
                Name = name,
                TeacherGroups = groupIds.Select(x => new TeacherGroup { GroupId = x }).ToList()
            };

            _appDbContext.Teachers.Add(teacher);
            _appDbContext.SaveChanges();
        }

        static void RemoveTeacher()
        {
            ShowTeacher();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var teacher = _appDbContext.Teachers
                .Include(x => x.TeacherGroups)
                .FirstOrDefault(x => x.Id == id);

            if (teacher == null)
            {
                Console.WriteLine("Not found");
            }
            else
            {
                _appDbContext.Teachers.Remove(teacher);
                _appDbContext.SaveChanges();
                Console.WriteLine("Removed");
            }
        }

        static void UpdateTeacher()
        {
            ShowTeacher();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var teacher = _appDbContext.Teachers
                .Include(x => x.TeacherGroups)
                .FirstOrDefault(x => x.Id == id);

            if (teacher == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            Console.WriteLine($"Name:({teacher.Name})");
            var name = Console.ReadLine();
            name = string.IsNullOrEmpty(name) ? teacher.Name : name;

            ShowGroup();
            Console.WriteLine("Group ids (comma separated, empty to keep current):");
            var groupIdsText = Console.ReadLine();

            teacher.Name = name;

            if (!string.IsNullOrWhiteSpace(groupIdsText))
            {
                var groupIds = groupIdsText
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(int.Parse)
                    .ToList();

                teacher.TeacherGroups ??= [];
                teacher.TeacherGroups.Clear();
                foreach (var groupId in groupIds)
                {
                    teacher.TeacherGroups.Add(new TeacherGroup { GroupId = groupId });
                }
            }

            _appDbContext.SaveChanges();
        }

        static void RemoveGroup()
        {
            ShowGroup();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var group = _appDbContext.Groups.Find(id);

            if (group == null)
            {
                Console.WriteLine("Not found");
            }
            else
            {
                _appDbContext.Groups.Remove(group);
                Console.WriteLine("Removed");
            }
        }
    
        static void UpdateGroup()
        {
            ShowGroup();
            Console.Write("Id:");
            int id = int.Parse(Console.ReadLine()!);

            var group = _appDbContext.Groups.Find(id);

            if (group == null)
            {
                Console.WriteLine("Not found");

                return;
            }

            Console.WriteLine($"Name:({group.Name})");
            var name = Console.ReadLine();
            Console.WriteLine($"Subject:({group.Subject})");
            var subject = Console.ReadLine();
            name = string.IsNullOrEmpty(name) ? group.Name : name;
            subject = string.IsNullOrEmpty(subject) ? group.Subject : subject;

            group.Name = name;
            group.Subject = subject;
            _appDbContext.SaveChanges();
        }   
    }
}
