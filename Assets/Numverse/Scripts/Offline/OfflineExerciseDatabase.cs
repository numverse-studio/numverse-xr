using System.Collections.Generic;
using UnityEngine;

public enum OfflineGrade
{
    Grade1 = 1,
    Grade2 = 2,
    Grade3 = 3
}

[System.Serializable]
public class OfflineExercise
{
    public string id;
    public string statement;   // enunciado
    public string[] options;   // siempre 4 opciones
    public int correctIndex;   // índice 0-3 de la opción correcta
}

public static class OfflineExerciseDatabase
{
    // Devuelve la lista de ejercicios según el grado
    public static List<OfflineExercise> GetExercisesForGrade(OfflineGrade grade)
    {
        switch (grade)
        {
            case OfflineGrade.Grade1:
                return GetGrade1Exercises();
            case OfflineGrade.Grade2:
                return GetGrade2Exercises();
            case OfflineGrade.Grade3:
                return GetGrade3Exercises();
            default:
                return GetGrade1Exercises();
        }
    }

    // ================== 1° GRADO ==================
    private static List<OfflineExercise> GetGrade1Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise
            {
                id = "1-1",
                statement = "¿Cuánto es 3 + 4?",
                options = new[] { "5", "6", "7", "8" },
                correctIndex = 2 // "7"
            },
            new OfflineExercise
            {
                id = "1-2",
                statement = "¿Cuánto es 9 - 5?",
                options = new[] { "3", "4", "5", "6" },
                correctIndex = 1 // "4"
            },
            new OfflineExercise
            {
                id = "1-3",
                statement = "Sofía tiene 5 caramelos y le regalan 3 más. ¿Cuántos caramelos tiene ahora?",
                options = new[] { "7", "8", "9", "10" },
                correctIndex = 1 // "8"
            },
            new OfflineExercise
            {
                id = "1-4",
                statement = "En una caja hay 10 pelotas. Se pierden 2. ¿Cuántas pelotas quedan?",
                options = new[] { "6", "7", "8", "9" },
                correctIndex = 2 // "8"
            }
        };
    }

    // ================== 2° GRADO ==================
    private static List<OfflineExercise> GetGrade2Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise
            {
                id = "2-1",
                statement = "¿Cuánto es 23 + 15?",
                options = new[] { "38", "37", "39", "36" },
                correctIndex = 0 // "38"
            },
            new OfflineExercise
            {
                id = "2-2",
                statement = "¿Cuánto es 40 - 17?",
                options = new[] { "23", "22", "24", "21" },
                correctIndex = 0 // "23"
            },
            new OfflineExercise
            {
                id = "2-3",
                statement = "Un cuaderno cuesta 7 soles. Si compras 4 cuadernos, ¿cuánto pagas en total?",
                options = new[] { "21", "24", "25", "28" },
                correctIndex = 3 // "28"
            },
            new OfflineExercise
            {
                id = "2-4",
                statement = "En una sala hay 35 alumnos. Llegan 7 más. ¿Cuántos alumnos hay ahora?",
                options = new[] { "41", "42", "43", "40" },
                correctIndex = 1 // "42"
            }
        };
    }

    // ================== 3° GRADO ==================
    private static List<OfflineExercise> GetGrade3Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise
            {
                id = "3-1",
                statement = "¿Cuánto es 6 × 4?",
                options = new[] { "20", "22", "24", "26" },
                correctIndex = 2 // "24"
            },
            new OfflineExercise
            {
                id = "3-2",
                statement = "¿Cuánto es 45 ÷ 5?",
                options = new[] { "7", "8", "9", "10" },
                correctIndex = 2 // "9"
            },
            new OfflineExercise
            {
                id = "3-3",
                statement = "En una caja hay 8 filas de 5 lápices cada una. ¿Cuántos lápices hay en total?",
                options = new[] { "30", "35", "40", "45" },
                correctIndex = 2 // "40"
            },
            new OfflineExercise
            {
                id = "3-4",
                statement = "Una niña lee 12 páginas al día. ¿Cuántas páginas lee en 5 días?",
                options = new[] { "50", "55", "60", "65" },
                correctIndex = 2 // "60"
            }
        };
    }
}
