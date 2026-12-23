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
    public string statement;
    public string[] options;
    public int correctIndex;
}

public static class OfflineExerciseDatabase
{
    // ================================
    //  GET RANDOM 5 QUESTIONS
    // ================================
    private static List<OfflineExercise> GetRandomFive(List<OfflineExercise> list)
    {
        // Shuffle
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            var temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }

        // Return only 5
        return list.GetRange(0, 5);
    }

    // ================================
    //  PUBLIC: GET EXERCISES BY GRADE
    // ================================
    public static List<OfflineExercise> GetExercisesForGrade(OfflineGrade grade)
    {
        switch (grade)
        {
            case OfflineGrade.Grade1:
                return GetRandomFive(GetGrade1Exercises());
            case OfflineGrade.Grade2:
                return GetRandomFive(GetGrade2Exercises());
            case OfflineGrade.Grade3:
                return GetRandomFive(GetGrade3Exercises());
        }

        return GetRandomFive(GetGrade1Exercises());
    }

    // ================================
    //  GRADE 1 — 10 QUESTIONS
    // ================================
    private static List<OfflineExercise> GetGrade1Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise { id="1-1", statement="¿Cuánto es 3 + 4?", options=new[]{"5","6","7","8"}, correctIndex=2 },
            new OfflineExercise { id="1-2", statement="¿Cuánto es 9 - 5?", options=new[]{"3","4","5","6"}, correctIndex=1 },
            new OfflineExercise { id="1-3", statement="Sofía tiene 5 caramelos y le regalan 3. ¿Cuántos tiene ahora?", options=new[]{"7","8","9","10"}, correctIndex=1 },
            new OfflineExercise { id="1-4", statement="En una caja hay 10 pelotas. Se pierden 2. ¿Cuántas quedan?", options=new[]{"6","7","8","9"}, correctIndex=2 },
            new OfflineExercise { id="1-5", statement="¿Cuánto es 5 + 5?", options=new[]{"9","10","11","12"}, correctIndex=1 },
            new OfflineExercise { id="1-6", statement="¿Cuánto es 12 - 7?", options=new[]{"4","5","6","7"}, correctIndex=1 },
            new OfflineExercise { id="1-7", statement="Luis tiene 4 globos y gana 6 más. ¿Cuántos globos tiene?", options=new[]{"8","9","10","11"}, correctIndex=2 },
            new OfflineExercise { id="1-8", statement="¿Cuánto es 2 + 9?", options=new[]{"10","11","12","9"}, correctIndex=1 },
            new OfflineExercise { id="1-9", statement="Un niño tiene 15 dulces y come 5. ¿Cuántos le quedan?", options=new[]{"5","8","10","12"}, correctIndex=2 },
            new OfflineExercise { id="1-10", statement="¿Cuánto es 7 + 2?", options=new[]{"8","9","10","7"}, correctIndex=1 }
        };
    }

    // ================================
    //  GRADE 2 — 10 QUESTIONS
    // ================================
    private static List<OfflineExercise> GetGrade2Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise { id="2-1", statement="¿Cuánto es 23 + 15?", options=new[]{"38","37","39","36"}, correctIndex=0 },
            new OfflineExercise { id="2-2", statement="¿Cuánto es 40 - 17?", options=new[]{"23","22","24","21"}, correctIndex=0 },
            new OfflineExercise { id="2-3", statement="Un cuaderno cuesta 7 soles. Si compras 4, ¿cuánto pagas?", options=new[]{"21","24","25","28"}, correctIndex=3 },
            new OfflineExercise { id="2-4", statement="En una sala hay 35 alumnos. Llegan 7 más. ¿Cuántos hay ahora?", options=new[]{"41","42","43","40"}, correctIndex=1 },
            new OfflineExercise { id="2-5", statement="¿Cuánto es 18 + 14?", options=new[]{"30","31","32","33"}, correctIndex=2 },
            new OfflineExercise { id="2-6", statement="¿Cuánto es 56 - 19?", options=new[]{"36","37","38","39"}, correctIndex=1 },
            new OfflineExercise { id="2-7", statement="Una caja tiene 8 filas de 4 lápices. ¿Cuántos lápices son?", options=new[]{"28","30","32","34"}, correctIndex=2 },
            new OfflineExercise { id="2-8", statement="Si Juan compra 3 manzanas de 5 soles cada una, ¿cuánto gasta?", options=new[]{"10","12","13","15"}, correctIndex=3 },
            new OfflineExercise { id="2-9", statement="El doble de 15 es:", options=new[]{"20","25","30","35"}, correctIndex=2 },
            new OfflineExercise { id="2-10", statement="La mitad de 40 es:", options=new[]{"10","15","20","25"}, correctIndex=2 }
        };
    }

    // ================================
    //  GRADE 3 — 10 QUESTIONS
    // ================================
    private static List<OfflineExercise> GetGrade3Exercises()
    {
        return new List<OfflineExercise>
        {
            new OfflineExercise { id="3-1", statement="¿Cuánto es 6 × 4?", options=new[]{"20","22","24","26"}, correctIndex=2 },
            new OfflineExercise { id="3-2", statement="¿Cuánto es 45 ÷ 5?", options=new[]{"7","8","9","10"}, correctIndex=2 },
            new OfflineExercise { id="3-3", statement="8 filas de 5 lápices. ¿Cuántos lápices?", options=new[]{"30","35","40","45"}, correctIndex=2 },
            new OfflineExercise { id="3-4", statement="12 páginas por día durante 5 días. ¿Cuántas páginas?", options=new[]{"50","55","60","65"}, correctIndex=2 },
            new OfflineExercise { id="3-5", statement="¿Cuánto es 9 × 7?", options=new[]{"54","56","63","72"}, correctIndex=2 },
            new OfflineExercise { id="3-6", statement="¿Cuánto es 81 ÷ 9?", options=new[]{"7","8","9","10"}, correctIndex=2 },
            new OfflineExercise { id="3-7", statement="Un rectángulo mide 8 cm por 3 cm. ¿Área?", options=new[]{"11","18","20","24"}, correctIndex=3 },
            new OfflineExercise { id="3-8", statement="¿Cuánto es 14 × 3?", options=new[]{"32","40","42","45"}, correctIndex=2 },
            new OfflineExercise { id="3-9", statement="Si tienes 100 caramelos y regalas 28, ¿cuántos quedan?", options=new[]{"60","65","70","72"}, correctIndex=3 },
            new OfflineExercise { id="3-10", statement="El doble de 27 es:", options=new[]{"52","54","56","58"}, correctIndex=1 }
        };
    }
}
