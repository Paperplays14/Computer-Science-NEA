using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SQLite;

public class DatabaseManager
{
    private SQLiteConnection database;

    private string databasePath;

    public DatabaseManager()
    {
        databasePath = Path.Combine(Application.persistentDataPath, "questions.db");

        Debug.Log($"Database location: {databasePath}");

        database = new SQLiteConnection(databasePath);

        database.CreateTable<Question>();

        Debug.Log("Database opened successfully.");
    }

    public void AddQuestion(string subject, string questionText, string answer, int difficulty)
    {
        Question question = new Question
        {
            Subject = subject,
            QuestionText = questionText,
            Answer = answer,
            Difficulty = difficulty
        };

        database.Insert(question);

        Debug.Log($"Question added: {questionText}");
    }

    public void AddInitialQuestions()
    {
        if (database.Table<Question>().Count() > 0)
        {
            return;
        }

        //TEST BASE QUESTION
        AddQuestion(
            "Maths",
            "What is 12 × 8?",
            "96",
            1
        );

    }


    public List<Question> GetQuestionsBySubject(string subject)
    {
        return database
            .Table<Question>()
            .Where(q => q.Subject == subject)
            .ToList();
    }

    public void CloseDatabase()
    {
        database?.Close();
    }
}