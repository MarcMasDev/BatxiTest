using System;
using System.Collections.Generic;

/*
 * Qué ES un quiz. Solo datos: es lo que se guarda en el .json y lo que se comparte con el código.
 */

[Serializable]
public class QuizData
{
    public string title = "";
    public string created = "";
    public float cooldownHours; //Espera entre repasos espaciados. Lo pone el profesor; 0 = la del balance
    public List<QuestionData> questions = new List<QuestionData>(); //Quiz normal: las mismas preguntas en cada repaso

    //Opcional: una versión distinta por repaso (por ejemplo, los mismos ejercicios con otros números).
    //Se completa al hacer todas las versiones, y después se repiten en orden: 1, 2, 1, 2...
    public List<QuizVariant> variants = new List<QuizVariant>();

    //Las preguntas del repaso número "attempt" (el primero es el 0)
    public List<QuestionData> GetQuestions(int attempt)
    {
        if (variants.Count == 0) return questions;
        return variants[attempt % variants.Count].questions;
    }
}

[Serializable]
public class QuizVariant
{
    public List<QuestionData> questions = new List<QuestionData>();
}

[Serializable]
public class QuestionData
{
    public string text = "";
    public List<string> answers = new List<string>();
    public int correct;
    public string explanation = ""; //Opcional: por qué es la correcta. Se enseña al responder
}
