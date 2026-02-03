namespace LifeTracker.Utils;

public static class Extensions
{
    public static bool NotEquals(this string str, string other) => !string.Equals(str, other);
}
