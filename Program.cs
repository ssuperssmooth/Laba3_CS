using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace laba3
{
    internal class Program
    {
        class Student
        {
            public string Institute;
            public string Department;
            public int Course;
            public string Group;
            public string Name;

            public Student(string name, string group, int course, string department, string institute)
            {
                Name = name;
                Group = group;
                Course = course;
                Department = department;
                Institute = institute;
            }
        }

        class Subject
        {
            public string Name;
            public string Department;

            public Subject(string name, string department)
            {
                Name = name;
                Department = department;
            }
        }

        class Group
        {
            public string Name;
            public List<Student> Students = new List<Student>();
        }

        class Department
        {
            public string Name;
            public List<Group> Groups = new List<Group>();
            public List<Subject> Subjects = new List<Subject>();
        }

        class Institute
        {
            public string Name;
            public List<Department> Departments = new List<Department>();
        }

        static List<Institute> institutes = new List<Institute>();
        static List<Student> allStudents = new List<Student>();
        static List<Subject> allSubjects = new List<Subject>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("МЕНЮ");
                Console.WriteLine("1. Добавить институт");
                Console.WriteLine("2. Добавить кафедру");
                Console.WriteLine("3. Добавить группу");
                Console.WriteLine("4. Добавить студента");
                Console.WriteLine("5. Добавить предмет");
                Console.WriteLine("6. Показать всех студентов");
                Console.WriteLine("7. Показать все кафедры и предметы");
                Console.WriteLine("8. Сохранить в файл");
                Console.WriteLine("9. Загрузить из файла");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();
                Console.WriteLine('\n');

                if (choice == "1") AddInstitute();
                else if (choice == "2") AddDepartment();
                else if (choice == "3") AddGroup();
                else if (choice == "4") AddStudent();
                else if (choice == "5") AddSubject();
                else if (choice == "6") ShowAllStudents();
                else if (choice == "7") ShowAllDepartmentsWithSubjects();
                else if (choice == "8") SaveToFile();
                else if (choice == "9") LoadFromFile();
                else if (choice == "0") break;
            }
        }

        static void AddInstitute()
        {
            Console.Write("Введите название института: ");
            string name = Console.ReadLine();
            institutes.Add(new Institute { Name = name });
            Console.WriteLine("Институт добавлен");
        }

        static void AddDepartment()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }
            Console.WriteLine("Институты:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }
            Console.Write("Выберите номер института: ");
            int instIndex = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Введите название кафедры: ");
            string name = Console.ReadLine();
            institutes[instIndex].Departments.Add(new Department { Name = name });
            Console.WriteLine("Кафедра добавлена");
        }

        static void AddGroup()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }
            Console.WriteLine("Институты:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }
            Console.Write("Выберите номер института: ");
            int instIndex = int.Parse(Console.ReadLine()) - 1;

            if (institutes[instIndex].Departments.Count == 0)
            {
                Console.WriteLine("Нет кафедр");
                return;
            }
            Console.WriteLine("Кафедры:");
            for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
            }
            Console.Write("Выберите номер кафедры: ");
            int deptIndex = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Введите название группы: ");
            string name = Console.ReadLine();
            institutes[instIndex].Departments[deptIndex].Groups.Add(new Group { Name = name });
            Console.WriteLine("Группа добавлена");
        }

        static void AddStudent()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }
            Console.WriteLine("Институты:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }
            Console.Write("Выберите номер института: ");
            int instIndex = int.Parse(Console.ReadLine()) - 1;

            if (institutes[instIndex].Departments.Count == 0)
            {
                Console.WriteLine("Нет кафедр");
                return;
            }
            Console.WriteLine("Кафедры:");
            for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
            }
            Console.Write("Выберите номер кафедры: ");
            int deptIndex = int.Parse(Console.ReadLine()) - 1;

            if (institutes[instIndex].Departments[deptIndex].Groups.Count == 0)
            {
                Console.WriteLine("Нет групп");
                return;
            }
            Console.WriteLine("Группы:");
            for (int i = 0; i < institutes[instIndex].Departments[deptIndex].Groups.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[deptIndex].Groups[i].Name}");
            }
            Console.Write("Выберите номер группы: ");
            int grpIndex = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Введите фамилию студента: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите курс: ");
            int course = int.Parse(Console.ReadLine());

            Student newStudent = new Student(
                lastName,
                institutes[instIndex].Departments[deptIndex].Groups[grpIndex].Name,
                course,
                institutes[instIndex].Departments[deptIndex].Name,
                institutes[instIndex].Name
            );

            institutes[instIndex].Departments[deptIndex].Groups[grpIndex].Students.Add(newStudent);
            allStudents.Add(newStudent);
            Console.WriteLine("Студент добавлен");
        }

        static void AddSubject()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }
            Console.WriteLine("Институты:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[i].Name}");
            }
            Console.Write("Выберите номер института: ");
            int instIndex = int.Parse(Console.ReadLine()) - 1;

            if (institutes[instIndex].Departments.Count == 0)
            {
                Console.WriteLine("Нет кафедр");
                return;
            }
            Console.WriteLine("Кафедры:");
            for (int i = 0; i < institutes[instIndex].Departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutes[instIndex].Departments[i].Name}");
            }
            Console.Write("Выберите номер кафедры: ");
            int deptIndex = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Введите название предмета: ");
            string subjectName = Console.ReadLine();

            Subject newSubject = new Subject(subjectName, institutes[instIndex].Departments[deptIndex].Name);
            institutes[instIndex].Departments[deptIndex].Subjects.Add(newSubject);
            allSubjects.Add(newSubject);
            Console.WriteLine("Предмет добавлен");
        }

        static void ShowAllStudents()
        {
            if (allStudents.Count == 0)
            {
                Console.WriteLine("Студентов нет");
                return;
            }
            Console.WriteLine("Список всех студентов:");
            foreach (Student student in allStudents)
            {
                Console.WriteLine($"{student.Name} | {student.Institute} | {student.Department} | {student.Course} | {student.Group}");
            }
        }

        static void ShowAllDepartmentsWithSubjects()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }

            Console.WriteLine("Список всех кафедр и их предметов:");
            foreach (var institute in institutes)
            {
                Console.WriteLine($"\nИнститут: {institute.Name}");

                if (institute.Departments.Count == 0)
                {
                    Console.WriteLine("  Нет кафедр");
                    continue;
                }

                foreach (var department in institute.Departments)
                {
                    Console.WriteLine($"  Кафедра: {department.Name}");

                    if (department.Subjects.Count == 0)
                    {
                        Console.WriteLine("    Нет предметов");
                    }
                    else
                    {
                        Console.WriteLine("    Предметы:");
                        foreach (var subject in department.Subjects)
                        {
                            Console.WriteLine($"      - {subject.Name}");
                        }
                    }

                    // Дополнительно показываем группы на кафедре
                    if (department.Groups.Count > 0)
                    {
                        Console.WriteLine("    Группы:");
                        foreach (var group in department.Groups)
                        {
                            Console.WriteLine($"      - {group.Name} (студентов: {group.Students.Count})");
                        }
                    }
                }
            }
        }

        static void SaveToFile()
        {
            Console.Write("Директория файла: ");
            string filename = Console.ReadLine();
            using (StreamWriter writer = new StreamWriter(filename))
            {
                // Сохраняем студентов
                writer.WriteLine("[Students]");
                foreach (Student student in allStudents)
                {
                    writer.WriteLine($"{student.Name};{student.Group};{student.Course};{student.Department};{student.Institute}");
                }

                // Сохраняем предметы
                writer.WriteLine("[Subjects]");
                foreach (Subject subject in allSubjects)
                {
                    writer.WriteLine($"{subject.Name};{subject.Department}");
                }
            }
            Console.WriteLine("Данные сохранены");
        }

        static void LoadFromFile()
        {
            Console.Write("Директория файла: ");
            string filename = Console.ReadLine();

            allStudents.Clear();
            allSubjects.Clear();
            institutes.Clear();

            using (StreamReader reader = new StreamReader(filename))
            {
                string line;
                string section = "";

                while ((line = reader.ReadLine()) != null)
                {
                    if (line == "[Students]")
                    {
                        section = "students";
                        continue;
                    }
                    else if (line == "[Subjects]")
                    {
                        section = "subjects";
                        continue;
                    }

                    if (section == "students" && !string.IsNullOrEmpty(line))
                    {
                        string[] parts = line.Split(';');
                        Student student = new Student(parts[0], parts[1], int.Parse(parts[2]), parts[3], parts[4]);
                        allStudents.Add(student);

                        // Восстанавливаем структуру институтов, кафедр и групп
                        Institute institute = institutes.FirstOrDefault(i => i.Name == student.Institute);
                        if (institute == null)
                        {
                            institute = new Institute { Name = student.Institute };
                            institutes.Add(institute);
                        }

                        Department department = institute.Departments.FirstOrDefault(d => d.Name == student.Department);
                        if (department == null)
                        {
                            department = new Department { Name = student.Department };
                            institute.Departments.Add(department);
                        }

                        Group group = department.Groups.FirstOrDefault(g => g.Name == student.Group);
                        if (group == null)
                        {
                            group = new Group { Name = student.Group };
                            department.Groups.Add(group);
                        }

                        group.Students.Add(student);
                    }
                    else if (section == "subjects" && !string.IsNullOrEmpty(line))
                    {
                        string[] parts = line.Split(';');
                        Subject subject = new Subject(parts[0], parts[1]);
                        allSubjects.Add(subject);

                        // Восстанавливаем привязку предметов к кафедрам
                        foreach (var institute in institutes)
                        {
                            Department department = institute.Departments.FirstOrDefault(d => d.Name == subject.Department);
                            if (department != null)
                            {
                                department.Subjects.Add(subject);
                                break;
                            }
                        }
                    }
                }
            }
            Console.WriteLine($"Загружено {allStudents.Count} студентов и {allSubjects.Count} предметов");
        }
    }
}