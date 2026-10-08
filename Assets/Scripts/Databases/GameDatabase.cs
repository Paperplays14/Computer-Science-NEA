using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameDatabase : MonoBehaviour
{
    public static GameDatabase Instance;

    public DatabaseManager database { get; private set; }

    private void Awake()
    {
        //Instance makes it stay in all scenes

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        database = new DatabaseManager();

        database.AddInitialQuestions();
    }

    
    // TESTING IF IT WORKS!!! 

    //private void Update()
    //{
    //    if(Input.GetKeyDown(KeyCode.W))
    //    {
    //        List<Question> questions = database.GetQuestionsBySubject("Maths");

    //        foreach (Question question in questions)
    //        {
    //            print(question.QuestionText);
    //        }
    //    }

    //    if (Input.GetKeyDown(KeyCode.S))
    //    {
    //        database.AddQuestion(
    //            "Maths",
    //            "5 + 5 = ?",
    //            "10",
    //            1
    //            );
    //    }
    //}
    private void OnApplicationQuit()
    {
        database.CloseDatabase();
    }
}