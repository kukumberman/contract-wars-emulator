namespace Emulator.WebApi.Utils;

public static class TimeUtility
{
    public static long FloorTimestampSeconds(long timestamp, long seconds)
    {
        return timestamp - (timestamp % seconds);
    }
}
