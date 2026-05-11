namespace WpfStudentList;

public class Student
{
    public string FullName { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;

    public override string ToString() => $"{FullName} ({Group})";
}
