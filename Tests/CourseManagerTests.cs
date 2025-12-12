using Xunit;
using System.Collections.Generic;

public class CourseManagerTests
{
    [Fact]
    public void AddCourse_ShouldAddCourseToSystem()
    {
        CourseManager manager = new CourseManager();
        OnlineCourse course = new OnlineCourse("CS101", "Программирование C#", "Zoom", "zoom.com/cs101");

        manager.AddCourse(course);

        Assert.Single(manager.GetAllCourses());
        Assert.Contains(course, manager.GetAllCourses());
    }

    [Fact]
    public void AssignTeacherToCourse_ShouldAssignTeacher()
    {
        CourseManager manager = new CourseManager();
        Teacher teacher = new Teacher("T001", "Иван Петров", "Информатика");
        OnlineCourse course = new OnlineCourse("CS101", "Программирование C#", "Zoom", "zoom.com/cs101");

        manager.AddTeacher(teacher);
        manager.AddCourse(course);

        manager.AssignTeacherToCourse("T001", "CS101");

        List<Course> courses = manager.GetCoursesByTeacher("T001");
        Assert.Single(courses);
        Assert.Equal(course, courses[0]);
    }

    [Fact]
    public void EnrollStudentInCourse_ShouldEnrollStudent()
    {
        CourseManager manager = new CourseManager();
        Student student = new Student("S001", "Алексей Иванов", "alex@mail.com");
        OnlineCourse course = new OnlineCourse("CS101", "Программирование C#", "Zoom", "zoom.com/cs101");

        manager.AddStudent(student);
        manager.AddCourse(course);

        manager.EnrollStudentInCourse("S001", "CS101");

        List<Student> studentsInCourse = manager.GetStudentsInCourse("CS101");
        Assert.Single(studentsInCourse);
        Assert.Contains(student, studentsInCourse);
    }

    [Fact]
    public void GetCoursesByTeacher_ShouldReturnCorrectCourses()
    {
        CourseManager manager = new CourseManager();
        Teacher teacher = new Teacher("T001", "Иван Петров", "Информатика");

        OnlineCourse course1 = new OnlineCourse("CS101", "Программирование C#", "Zoom", "zoom.com/cs101");
        OfflineCourse course2 = new OfflineCourse("MATH101", "Математика", "Аудитория 101", 30);
        OnlineCourse course3 = new OnlineCourse("CS102", "Базы данных", "Teams", "teams.com/db");

        manager.AddTeacher(teacher);
        manager.AddCourse(course1);
        manager.AddCourse(course2);
        manager.AddCourse(course3);

        manager.AssignTeacherToCourse("T001", "CS101");
        manager.AssignTeacherToCourse("T001", "MATH101");

        List<Course> teacherCourses = manager.GetCoursesByTeacher("T001");

        Assert.Equal(2, teacherCourses.Count);
        Assert.Contains(course1, teacherCourses);
        Assert.Contains(course2, teacherCourses);
    }

    [Fact]
    public void OfflineCourse_CannotExceedCapacity()
    {
        OfflineCourse course = new OfflineCourse("MATH101", "Математика", "Аудитория 101", 2);
        Student student1 = new Student("S001", "Алексей", "alex@mail.com");
        Student student2 = new Student("S002", "Мария", "maria@mail.com");
        Student student3 = new Student("S003", "Дмитрий", "dmitry@mail.com");

        course.AddStudent(student1);
        course.AddStudent(student2);

        Assert.Equal(2, course.GetStudentCount());

        Assert.Throws<System.Exception>(() => course.AddStudent(student3));
    }

    [Fact]
    public void Polymorphism_DifferentCourseTypesHaveDifferentBehavior()
    {
        OnlineCourse onlineCourse = new OnlineCourse("CS101", "Программирование", "Zoom", "link");
        OfflineCourse offlineCourse = new OfflineCourse("MATH101", "Математика", "Аудитория 101", 30);

        Assert.Equal("Онлайн-курс", onlineCourse.GetCourseType());
        Assert.Equal("Офлайн-курс", offlineCourse.GetCourseType());
    }
}