using System;

public class OfflineCourse : Course
{
    public string Classroom { get; set; }
    public int Capacity { get; set; }

    public OfflineCourse(string courseId, string name, string classroom, int capacity)
        : base(courseId, name)
    {
        Classroom = classroom;
        Capacity = capacity;
    }

    public override void AddStudent(Student student)
    {
        if (Students.Count < Capacity)
        {
            Students.Add(student);
        }
        else
        {
            throw new Exception("Нет свободных мест в аудитории");
        }
    }

    public override string GetCourseType()
    {
        return "Офлайн-курс";
    }
}
