using System.Collections.Generic;

public class CourseManager
{
    public List<Course> Courses = new List<Course>();
    public List<Teacher> Teachers = new List<Teacher>();
    public List<Student> Students = new List<Student>();

    public void AddCourse(Course course)
    {
        Courses.Add(course);
    }

    public void RemoveCourse(string courseId)
    {
        Course courseToRemove = null;
        foreach (Course course in Courses)
        {
            if (course.CourseId == courseId)
            {
                courseToRemove = course;
                break;
            }
        }

        if (courseToRemove != null)
        {
            Courses.Remove(courseToRemove);
        }
    }

    public void AddTeacher(Teacher teacher)
    {
        Teachers.Add(teacher);
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public void AssignTeacherToCourse(string teacherId, string courseId)
    {
        Teacher foundTeacher = null;
        foreach (Teacher teacher in Teachers)
        {
            if (teacher.Id == teacherId)
            {
                foundTeacher = teacher;
                break;
            }
        }

        Course foundCourse = null;
        foreach (Course course in Courses)
        {
            if (course.CourseId == courseId)
            {
                foundCourse = course;
                break;
            }
        }

        if (foundTeacher != null && foundCourse != null)
        {
            foundCourse.AssignTeacher(foundTeacher);
        }
    }

    public void EnrollStudentInCourse(string studentId, string courseId)
    {
        Student foundStudent = null;
        foreach (Student student in Students)
        {
            if (student.Id == studentId)
            {
                foundStudent = student;
                break;
            }
        }

        Course foundCourse = null;
        foreach (Course course in Courses)
        {
            if (course.CourseId == courseId)
            {
                foundCourse = course;
                break;
            }
        }

        if (foundStudent != null && foundCourse != null)
        {
            foundCourse.AddStudent(foundStudent);
        }
    }

    public List<Course> GetCoursesByTeacher(string teacherId)
    {
        List<Course> result = new List<Course>();

        foreach (Course course in Courses)
        {
            if (course.Teacher != null && course.Teacher.Id == teacherId)
            {
                result.Add(course);
            }
        }

        return result;
    }

    public List<Student> GetStudentsInCourse(string courseId)
    {
        foreach (Course course in Courses)
        {
            if (course.CourseId == courseId)
            {
                return course.Students;
            }
        }

        return new List<Student>();
    }

    public List<Course> GetAllCourses()
    {
        return Courses;
    }

    public string GetStatistics()
    {
        int totalStudentsInCourses = 0;
        foreach (Course course in Courses)
        {
            totalStudentsInCourses += course.GetStudentCount();
        }

        return $"Всего курсов: {Courses.Count}, " +
               $"Преподавателей: {Teachers.Count}, " +
               $"Студентов в системе: {Students.Count}, " +
               $"Всего записей на курсы: {totalStudentsInCourses}";
    }
}