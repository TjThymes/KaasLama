using System;

// because unity doesnt support it (.net version too old)
public readonly struct DateOnly
{
    public readonly int Year;
    public readonly int Month;
    public readonly int Day;

    public DateOnly(DateTime date)
    {
        Year = date.Year;
        Month = date.Month;
        Day = date.Day;
    }

    public override string ToString()
    {
        return $"{Year}-{Month:D2}-{Day:D2}";
    }
}