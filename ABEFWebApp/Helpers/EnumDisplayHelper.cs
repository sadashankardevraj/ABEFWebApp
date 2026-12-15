using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ABEFWebApp.Helpers;

public static class EnumDisplayHelper
{
    public static string GetDisplayName(Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.GetName() ?? value.ToString();
    }

    public static string GetDisplayName<TEnum>(string? name) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        if (!Enum.TryParse<TEnum>(name.Trim(), ignoreCase: true, out var value))
        {
            return name;
        }

        return GetDisplayName(value);
    }
}
