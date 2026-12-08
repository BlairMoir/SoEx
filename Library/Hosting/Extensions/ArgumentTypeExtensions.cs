using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace SoEx.Hosting.Extensions
{
    internal static class ArgumentTypeExtensions
    {
        internal static T? ToResponseType<T>(this object? value)
        {
            return (T?)value.ToTargetType(typeof(T));
        }

        internal static object? ToArgumentType(this object? value, Type targetType)
        {
            return ToTargetType(value, targetType);
        }

        private static object? ToTargetType(this object? value, Type targetType)
        {
            if (value is null)
                return null;

            if (targetType.IsInstanceOfType(value))
                return value;

            targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (targetType.IsEnum && value is string stringArgument)
                return Enum.Parse(targetType, stringArgument, ignoreCase: true);

            if (targetType.IsEnum)
                return Enum.ToObject(targetType, value);

            if (targetType == typeof(DateTime) && value is string dateTimeArgument)
                return DateTime.Parse(dateTimeArgument, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

            TypeConverter converter = TypeDescriptor.GetConverter(targetType);
            if (converter.CanConvertFrom(value.GetType()))
                return converter.ConvertFrom(null, CultureInfo.InvariantCulture, value);

            if (converter.CanConvertFromWrappedProperty(targetType))
                return converter.ConvertFromWrappedProperty(targetType, value);

            return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
        }

        private static bool CanConvertFromWrappedProperty(this TypeConverter converter, Type targetType)
        {
            PropertyInfo? property = targetType.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);

            if (property is null)
                return false;

            Type wrappedType = property.PropertyType;
            return converter.CanConvertFrom(wrappedType);
        }
        private static object? ConvertFromWrappedProperty(this TypeConverter converter, Type targetType, object value)
        {
            PropertyInfo? property = targetType.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);

            if (property is null)
                throw new ArgumentException($"Property does not have a value ({targetType})");

            Type wrappedType = property.PropertyType;
            object? wrappedValue = value.ChangeType(wrappedType);

            if (wrappedValue is null)
                return null;

            return converter.ConvertFrom(null, CultureInfo.InvariantCulture, wrappedValue);
        }

        private static object? ChangeType(this object value, Type wrappedType)
        {
            if (value is IConvertible && typeof(IConvertible).IsAssignableFrom(wrappedType))
                return Convert.ChangeType(value, wrappedType, CultureInfo.InvariantCulture);

            TypeConverter converter = TypeDescriptor.GetConverter(wrappedType);
            if (converter.CanConvertFrom(value.GetType()))
                return converter.ConvertFrom(null, CultureInfo.InvariantCulture, value);

            throw new InvalidCastException($"Cannot convert {value.GetType()} to {wrappedType}");
        }


        internal static async Task<object?> TaskResult(this object value)
        {
            if (value is Task task)
            {
                await task;
                PropertyInfo? property = task.GetType().GetProperty("Result", BindingFlags.Public | BindingFlags.Instance);
                if (property == null)
                    throw new InvalidOperationException($"Task does not have a return value ({task.GetType()})");
                return property.GetValue(task);
            }
            throw new ArgumentException("Value must be a task");
        }
    }
}
