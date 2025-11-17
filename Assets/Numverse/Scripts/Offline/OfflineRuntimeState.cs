using UnityEngine;

public static class OfflineRuntimeState
{
    public static OfflineGrade SelectedGrade = OfflineGrade.Grade1;

    public static void SetGrade(OfflineGrade grade)
    {
        SelectedGrade = grade;
    }

    public static OfflineGrade GetGrade()
    {
        return SelectedGrade;
    }
}
