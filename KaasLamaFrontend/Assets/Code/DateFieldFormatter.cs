using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DateFieldFormatter : MonoBehaviour
{
    public TMP_InputField inputField;
    private bool isFormatting;

    void Start()
    {
        inputField.onValueChanged.AddListener(OnValueChanged);
        inputField.onValidateInput += OnValidateInput;
    }

    // Only allow digits
    private char OnValidateInput(string text, int charIndex, char addedChar)
    {
        return char.IsDigit(addedChar) ? addedChar : '\0';
    }

    void OnValueChanged(string input)
    {
        if (isFormatting) return;
        isFormatting = true;

        int oldCaret = inputField.caretPosition;

        // Strip non-numbers
        string numbers = "";
        foreach (char c in input)
            if (char.IsDigit(c)) numbers += c;

        if (numbers.Length > 8)
            numbers = numbers[..8];

        // Split numbers
        string dayStr = numbers.Length >= 2 ? numbers[..2] : numbers;
        string monthStr = numbers.Length >= 4 ? numbers[2..4] : (numbers.Length > 2 ? numbers[2..] : "");
        string yearStr = numbers.Length > 4 ? numbers[4..] : "";

        int day = dayStr.Length > 0 ? int.Parse(dayStr) : 0;
        int month = monthStr.Length > 0 ? int.Parse(monthStr) : 0;
        int year = yearStr.Length > 0 ? int.Parse(yearStr) : 0;

        // Clamp month/day
        if (month > 12) month = 12;
        if (month < 1 && monthStr.Length == 2) month = 1;

        if (month > 0 && day > 0)
        {
            int maxDay = 31;
            if (month == 2)
                maxDay = (year > 0 && DateTime.IsLeapYear(year)) ? 29 : 28;
            else if (month == 4 || month == 6 || month == 9 || month == 11)
                maxDay = 30;

            if (day > maxDay) day = maxDay;
            if (day < 1 && dayStr.Length == 2) day = 1;
        }

        // Rebuild strings
        dayStr = dayStr.Length == 2 ? day.ToString("D2") : dayStr;
        monthStr = monthStr.Length == 2 ? month.ToString("D2") : monthStr;
        yearStr = yearStr.Length == 4 ? year.ToString("D4") : yearStr;

        string formatted = dayStr;
        if (monthStr.Length > 0) formatted += "/" + monthStr;
        if (yearStr.Length > 0) formatted += "/" + yearStr;

        // Count slashes before old caret
        int slashesBeforeCaret = CountCharBefore(input, '/', oldCaret);

        // Count total slashes after formatting
        int totalSlashes = CountChar(formatted, '/');

        inputField.SetTextWithoutNotify(formatted);

        StartCoroutine(FixCaret(formatted, oldCaret, slashesBeforeCaret, totalSlashes));

        isFormatting = false;
    }

    IEnumerator FixCaret(string text, int oldCaret, int slashesBeforeCaret, int totalSlashes)
    {
        yield return null;

        int newCaret = oldCaret;

        // Move caret past new slashes inserted before the old position
        newCaret += totalSlashes - slashesBeforeCaret;

        // Clamp
        newCaret = Mathf.Clamp(newCaret, 0, text.Length);

        inputField.caretPosition = newCaret;
    }

    int CountChar(string s, char c)
    {
        int count = 0;
        foreach (char ch in s)
            if (ch == c) count++;
        return count;
    }

    int CountCharBefore(string s, char c, int index)
    {
        int count = 0;
        for (int i = 0; i < Mathf.Min(index, s.Length); i++)
            if (s[i] == c) count++;
        return count;
    }

    // Optional: safe parsing - returns a DateOnly instead of DateTime
    public bool TryGetDate(out DateOnly date)
    {
        date = default;

        if (DateTime.TryParseExact(
            inputField.text,
            "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out DateTime dt
        ))
        {
            date = new DateOnly(dt);
            return true;
        }

        return false;
    }
    public DateOnly GetDate()
    {
        {
            if (TryGetDate(out DateOnly date))
                return date;

            throw new FormatException($"Input '{inputField.text}' is not a valid date in dd/MM/yyyy format.");
        }
    }
}