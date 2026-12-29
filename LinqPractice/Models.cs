



public record Teacher(int Id, string Name, int Experience, string City);
public record Course(int Id, string Title, int Price, int Hours, int TeacherId);
public record StudyGroup(int Id, string Name, int CourseId, DateOnly StartDate, bool IsOnline);
public record Student(int Id, string Name, int Age, string City, string? Phone, int GroupId);
public record Grade(int Id, int StudentId, string Topic, int Score, DateOnly Date);
