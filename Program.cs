using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Система управления курсами университета ===\n");

        CourseManager manager = new CourseManager();

        Teacher teacher1 = new Teacher("T001", "Иван Петров", "Информатика");
        Teacher teacher2 = new Teacher("T002", "Мария Сидорова", "Математика");

        manager.AddTeacher(teacher1);
        manager.AddTeacher(teacher2);

        Console.WriteLine("Добавлены преподаватели:");
        Console.WriteLine($"1. {teacher1.Name} - {teacher1.Department}");
        Console.WriteLine($"2. {teacher2.Name} - {teacher2.Department}");
        Console.WriteLine();

        Student student1 = new Student("S001", "Алексей Иванов", "alex@university.ru");
        Student student2 = new Student("S002", "Екатерина Смирнова", "kate@university.ru");
        Student student3 = new Student("S003", "Дмитрий Кузнецов", "dima@university.ru");

        manager.AddStudent(student1);
        manager.AddStudent(student2);
        manager.AddStudent(student3);

        Console.WriteLine("Добавлены студенты:");
        Console.WriteLine($"1. {student1.Name} ({student1.Email})");
        Console.WriteLine($"2. {student2.Name} ({student2.Email})");
        Console.WriteLine($"3. {student3.Name} ({student3.Email})");
        Console.WriteLine();

        OnlineCourse onlineCourse = new OnlineCourse("CS101", "Программирование на C#", "Microsoft Teams", "teams.com/csharp");
        OfflineCourse offlineCourse = new OfflineCourse("MATH201", "Линейная алгебра", "Аудитория 301", 25);

        manager.AddCourse(onlineCourse);
        manager.AddCourse(offlineCourse);

        Console.WriteLine("Добавлены курсы:");
        Console.WriteLine($"1. {onlineCourse.Name} ({onlineCourse.GetCourseType()})");
        Console.WriteLine($"2. {offlineCourse.Name} ({offlineCourse.GetCourseType()})");
        Console.WriteLine();

        manager.AssignTeacherToCourse("T001", "CS101");
        manager.AssignTeacherToCourse("T002", "MATH201");

        Console.WriteLine("Преподаватели назначены на курсы:");
        Console.WriteLine($"• {teacher1.Name} → {onlineCourse.Name}");
        Console.WriteLine($"• {teacher2.Name} → {offlineCourse.Name}");
        Console.WriteLine();

        manager.EnrollStudentInCourse("S001", "CS101");
        manager.EnrollStudentInCourse("S002", "CS101");
        manager.EnrollStudentInCourse("S003", "CS101");
        manager.EnrollStudentInCourse("S001", "MATH201");

        Console.WriteLine("Студенты записаны на курсы.");
        Console.WriteLine();

        Console.WriteLine("=== Список всех курсов ===");
        foreach (Course course in manager.GetAllCourses())
        {
            Console.WriteLine($"Курс: {course.Name} ({course.GetCourseType()})");

            if (course.Teacher != null)
            {
                Console.WriteLine($"Преподаватель: {course.Teacher.Name}");
            }
            else
            {
                Console.WriteLine($"Преподаватель: Не назначен");
            }

            Console.WriteLine($"Студентов: {course.GetStudentCount()}");

            List<Student> studentsInCourse = manager.GetStudentsInCourse(course.CourseId);

            if (studentsInCourse.Count > 0)
            {
                Console.WriteLine("Студенты на курсе:");

                foreach (Student student in studentsInCourse)
                {
                    Console.WriteLine($"  • {student.Name}");
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine("=== Курсы преподавателя Ивана Петрова ===");
        List<Course> teacherCourses = manager.GetCoursesByTeacher("T001");

        foreach (Course course in teacherCourses)
        {
            Console.WriteLine($"• {course.Name} ({course.GetCourseType()})");
        }

        Console.WriteLine();

        Console.WriteLine("=== Статистика системы ===");
        Console.WriteLine(manager.GetStatistics());
        Console.WriteLine();

        Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
        Console.ReadKey();
    }
}