public class OnlineCourse : Course
{
    public string Platform { get; set; }
    public string MeetingLink { get; set; }

    public OnlineCourse(string courseId, string name, string platform, string meetingLink)
        : base(courseId, name)
    {
        Platform = platform;
        MeetingLink = meetingLink;
    }

    public override string GetCourseType()
    {
        return "Онлайн-курс";
    }
}