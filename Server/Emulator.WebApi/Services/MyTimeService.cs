namespace Emulator.WebApi.Services;

internal sealed class MyTimeService
{
    public string GetNowString()
    {
        return DateTime.UtcNow.ToString();
    }

    public long GetNowTimestamp()
    {
        return new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds();
    }
}
