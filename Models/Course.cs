using System.Collections.Generic;

public abstract class Course
{
    public string CourseId { get; set; }
    public string Name { get; set; }
    public Teacher Teacher { get; set; }
    public List<Student> Students { get; set; }

    public Course(string courseId, string name)
    {
        CourseId = courseId;
        Name = name;
        Students = new List<Student>();
    }

    public void AssignTeacher(Teacher teacher)
    {
        Teacher = teacher;
    }

    public virtual void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public int GetStudentCount()
    {
        return Students.Count;
    }

    public abstract string GetCourseType();
}