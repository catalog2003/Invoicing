using System.Collections;
using System.Reflection;

namespace Invoicing.Common
{
    public class NormalizeModel
    {
        public static string NormalizeString(object value)
        {
            if (value == null)
                return string.Empty;

            return value.ToString()
                        .Trim()
                        .Replace("\u00A0", " ")
                        .Replace("\t", " ")
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .ToUpperInvariant();
        }

        public static int? ToInt(object value)
        {
            if (value == null) return null;
            return int.TryParse(value.ToString(), out var result) ? result : (int?)null;
        }

        public static decimal? ToDecimal(object value)
        {
            if (value == null) return null;
            return decimal.TryParse(value.ToString(), out var result) ? result : (decimal?)null;
        }

        public static double? ToDouble(object value)
        {
            if (value == null) return null;
            return double.TryParse(value.ToString(), out var result) ? result : (double?)null;
        }

        public static DateTime? ToDate(object value)
        {
            if (value == null) return null;
            return DateTime.TryParse(value.ToString(), out var result) ? result : (DateTime?)null;
        }


        //public string? NormalizeString(string? str)
        //{
        //    return str?.ToLower() switch
        //    {
        //        "undefined" or "null" or "" => null,
        //        _ => str?.Trim()
        //    };
        //}
        public string? NormalizeString(string? str)
        {
            var trimmed = str?.Trim();

            if (string.IsNullOrEmpty(trimmed) ||
                trimmed.Equals("undefined", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return trimmed;
        }

        public int? NormalizeInt(int? number)
        {
            return number == null ? 0 : number;
        }

        public long? NormalizeLong(long? number)
        {
            return number == null ? 0 : number;
        }

        public decimal? NormalizeDecimal(decimal? number)
        {
            return number == null ? 0 : number;
        }

        public float? NormalizeFloat(float? number)
        {
            return number == null ? 0 : number;
        }

        public double? NormalizeDouble(double? number)
        {
            return number == null ? 0 : number;
        }


        public DateTime? ConvertToIST(DateTime? utcDateTime)
        {
            if (utcDateTime.HasValue)
            {
                TimeZoneInfo istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime utcDate = utcDateTime.Value;
                return TimeZoneInfo.ConvertTimeFromUtc(utcDate, istTimeZone);
            }
            return null;
        }
        private bool IsPrimitiveOrKnown(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(Guid)
                || type == typeof(float)
                || type == typeof(double)
                || type == typeof(long)
                || type == typeof(int);
        }


        public  T NormalizingModel<T>(T data) where T : class
        {
            if (data == null) return null;

            var type = data.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                if (!prop.CanRead || !prop.CanWrite)
                    continue;

                var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                var value = prop.GetValue(data);

                if (value == null) continue;

                // Primitive type normalization
                if (propType == typeof(string))
                    prop.SetValue(data, NormalizeString(value as string));
                else if (propType == typeof(int))
                    prop.SetValue(data, NormalizeInt((int?)value));
                else if (propType == typeof(long))
                    prop.SetValue(data, NormalizeLong((long?)value));
                else if (propType == typeof(float))
                    prop.SetValue(data, NormalizeFloat((float?)value));
                else if (propType == typeof(double))
                    prop.SetValue(data, NormalizeDouble((double?)value));
                else if (propType == typeof(decimal))
                    prop.SetValue(data, NormalizeDecimal((decimal?)value));
                else if (propType == typeof(DateTime))
                    prop.SetValue(data, ConvertToIST((DateTime?)value));

                // List/collection normalization
                else if (typeof(IEnumerable).IsAssignableFrom(prop.PropertyType) && prop.PropertyType != typeof(string))
                {
                    var elementType = prop.PropertyType.IsGenericType
                        ? prop.PropertyType.GetGenericArguments()[0]
                        : null;

                    if (elementType != null && !IsPrimitiveOrKnown(elementType))
                    {
                        foreach (var item in (IEnumerable)value)
                        {
                            NormalizingModel(item);
                        }
                    }
                }

                // Nested DTO normalization
                else if (!IsPrimitiveOrKnown(propType))
                {
                    NormalizingModel(value);
                }
            }

            return data;
        }

        public List<T> NormalizeModelList<T>(List<T> list)
        {
            if (list == null) return null;

            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                if (item == null) continue;

                var itemType = typeof(T);
                var underlyingType = Nullable.GetUnderlyingType(itemType) ?? itemType;

                if (IsPrimitiveOrKnown(underlyingType))
                {
                    // Handle primitive normalization
                    if (underlyingType == typeof(string))
                        list[i] = (T)(object?)NormalizeString(item as string);
                    else if (underlyingType == typeof(int))
                        list[i] = (T)(object)NormalizeInt((int?)(object)item);
                    else if (underlyingType == typeof(long))
                        list[i] = (T)(object)NormalizeLong((long?)(object)item);
                    else if (underlyingType == typeof(float))
                        list[i] = (T)(object)NormalizeFloat((float?)(object)item);
                    else if (underlyingType == typeof(double))
                        list[i] = (T)(object)NormalizeDouble((double?)(object)item);
                    else if (underlyingType == typeof(decimal))
                        list[i] = (T)(object)NormalizeDecimal((decimal?)(object)item);
                    else if (underlyingType == typeof(DateTime))
                        list[i] = (T)(object)ConvertToIST((DateTime?)(object)item);
                }
                else if (!underlyingType.IsValueType) 
                {
                    NormalizingModel((object)item);
                }
            }

            return list;
        }
    }
}
