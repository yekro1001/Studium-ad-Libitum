using System;
using UnityEngine;

[Serializable]
public struct GradeInfo
{
    public int highscore;
    public Grades grade;

    public GradeInfo(int highScore, Grades grade)
    {
        this.highscore = highScore;
        this.grade = grade;
    }
}
