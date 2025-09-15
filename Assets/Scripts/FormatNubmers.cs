using System;
using UnityEngine;
public static class FormatNumbers
{
    private static string[] names = new[] { "", "K", "M", "B", "T" };

    public static string FormatNum(float numbers)
    {
        if (numbers == 0) return "0";
        numbers = (float)Mathf.Round(numbers);

        int i = 0;
        while (i + 1 < names.Length && numbers >= 1000f) 
        {
            numbers /= 1000f;
            i++;
        }
        return numbers.ToString("#.##") + names[i];
    }

}
