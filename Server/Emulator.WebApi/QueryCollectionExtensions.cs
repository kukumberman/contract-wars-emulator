using System.Reflection;

namespace Emulator.WebApi;

public static class QueryCollectionExtensions
{
    // https://github.com/dotnet/aspnetcore/blob/52230ffce8a948419c07d22e1e18e309767bb203/src/Shared/RequestDelegateCreationMessages.cs#L19

    public const string ParameterBindingFailedExceptionMessage =
        @"Failed to bind parameter ""{0} {1}"" from ""{2}"".";

    public const string RequiredParameterNotProvidedExceptionMessage =
        @"Required parameter ""{0} {1}"" was not provided from {2}.";

    public static T? DeserializeObject<T>(this IQueryCollection query)
        where T : new()
    {
        var instance = query.DeserializeObject(typeof(T));

        if (instance != null)
        {
            return (T)instance;
        }

        return default;
    }

    public static object? DeserializeObject(this IQueryCollection query, Type type)
    {
        var obj = Activator.CreateInstance(type);

        if (obj == null)
        {
            return null;
        }

        var properties = type.GetProperties(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty
        );

        foreach (var prop in properties)
        {
            if (query.TryGetValue(prop.Name, out var value))
            {
                var valueString = value[0];

                try
                {
                    var convertedValue = Convert.ChangeType(valueString, prop.PropertyType);
                    prop.SetValue(obj, convertedValue);
                }
                catch
                {
                    throw new BadHttpRequestException(
                        string.Format(
                            ParameterBindingFailedExceptionMessage,
                            prop.PropertyType.Name,
                            prop.Name,
                            valueString
                        )
                    );
                }
            }
            else
            {
                throw new BadHttpRequestException(
                    string.Format(
                        RequiredParameterNotProvidedExceptionMessage,
                        prop.PropertyType.Name,
                        prop.Name,
                        "query string"
                    )
                );
            }
        }

        return obj;
    }
}
