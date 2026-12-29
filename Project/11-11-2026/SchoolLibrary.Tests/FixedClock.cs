namespace SchoolLibrary.Tests;

internal sealed class FixedClock : TimeProvider
{
    private DateTimeOffset now = new(2026, 12, 20, 15, 30, 0, TimeSpan.Zero);

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public override DateTimeOffset GetUtcNow() => now;
    public void AdvanceDays(int days) => now = now.AddDays(days);
}
