using SQLite;

public class Question
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public string Subject { get; set; }

    public string QuestionText { get; set; }

    public string Answer { get; set; }

    public int Difficulty { get; set; }
}