using UnityEngine;

public static class ProfilePrefs
{
    public const string KEY_AVATAR = "SelectedAvatar";   // "boy" | "girl"
    public const string KEY_GRADE = "SelectedGrade";    // 1 | 2 | 3

    public static bool HasAvatar()
    {
        var v = PlayerPrefs.GetString(KEY_AVATAR, "");
        return v == "boy" || v == "girl";
    }

    public static bool HasGrade()
    {
        var g = PlayerPrefs.GetInt(KEY_GRADE, 0);
        return g >= 1 && g <= 3;
    }

    public static string GetAvatar() => PlayerPrefs.GetString(KEY_AVATAR, "");
    public static int GetGrade() => PlayerPrefs.GetInt(KEY_GRADE, 0);

    public static void Save(string avatar, int grade)
    {
        if (!string.IsNullOrEmpty(avatar))
            PlayerPrefs.SetString(KEY_AVATAR, avatar);
        if (grade >= 1 && grade <= 3)
            PlayerPrefs.SetInt(KEY_GRADE, grade);

        PlayerPrefs.Save();
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(KEY_AVATAR);
        PlayerPrefs.DeleteKey(KEY_GRADE);
    }
}
