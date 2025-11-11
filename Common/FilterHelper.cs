using System;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;
using Invoicing.Models;

public static class FilterHelper
{
    public static Expression<Func<T, bool>>? BuildFilterExpression<T>(IEnumerable<FilterRule> filters)
    {
        if (filters == null || !filters.Any())
            return null;

        ParameterExpression param = Expression.Parameter(typeof(T), "x");
        Expression? finalExpr = null;

        foreach (var filter in filters)
        {
            var props = filter.Field.Split('.');
            Expression propExpr = param;

            bool isCollection = false;
            Type? collectionElementType = null;
            int collectionIndex = -1;

            // Walk the property path
            for (int i = 0; i < props.Length; i++)
            {
                var propInfo = propExpr.Type.GetProperty(props[i]);
                if (propInfo == null)
                    throw new Exception($"Property '{props[i]}' not found on type '{propExpr.Type.Name}'");

                propExpr = Expression.Property(propExpr, propInfo);

                // Detect collection (IEnumerable but not string)
                if (typeof(IEnumerable).IsAssignableFrom(propExpr.Type) && propExpr.Type != typeof(string))
                {
                    isCollection = true;
                    collectionIndex = i;

                    // Determine element type
                    if (propExpr.Type.IsGenericType)
                    {
                        collectionElementType = propExpr.Type.GenericTypeArguments[0];
                    }
                    else
                    {
                        var ienum = propExpr.Type.GetInterfaces()
                            .FirstOrDefault(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));
                        if (ienum != null)
                            collectionElementType = ienum.GetGenericArguments()[0];
                        else
                            throw new Exception($"Cannot determine element type for collection '{propExpr.Type.Name}'");
                    }

                    break; // Stop processing further properties; handled inside Any()
                }
            }

            Expression comparison;

            if (isCollection && collectionElementType != null)
            {
                // Build Any() expression for collection
                var innerParam = Expression.Parameter(collectionElementType, "c");
                Expression innerExpr = innerParam;

                // Remaining path after collection
                var remainingProps = props.Skip(collectionIndex + 1).ToArray();
                if (remainingProps.Length == 0) remainingProps = new[] { props.Last() };

                foreach (var p in remainingProps)
                {
                    var innerPropInfo = innerExpr.Type.GetProperty(p);
                    if (innerPropInfo == null)
                        throw new Exception($"Property '{p}' not found on type '{innerExpr.Type.Name}'");
                    innerExpr = Expression.Property(innerExpr, innerPropInfo);
                }

                object? convertedValue = ConvertToPropertyType(innerExpr.Type, filter.Value);
                var innerComparison = BuildComparison(innerExpr, filter.Operator, convertedValue);
                var lambda = Expression.Lambda(innerComparison, innerParam);

                comparison = Expression.Call(
                    typeof(Enumerable),
                    "Any",
                    new Type[] { collectionElementType },
                    propExpr,
                    lambda
                );
            }
            else
            {
                // Scalar or nested single object
                object? convertedValue = ConvertToPropertyType(propExpr.Type, filter.Value);
                comparison = BuildComparison(propExpr, filter.Operator, convertedValue);
            }

            finalExpr = finalExpr == null ? comparison : Expression.AndAlso(finalExpr, comparison);
        }

        return finalExpr != null ? Expression.Lambda<Func<T, bool>>(finalExpr, param) : null;
    }

    private static object? ConvertToPropertyType(Type propertyType, object value)
    {
        Type underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (underlyingType.IsEnum)
            return Enum.Parse(underlyingType, value.ToString()!);
        if (underlyingType == typeof(Guid))
            return Guid.Parse(value.ToString()!);
        if (underlyingType == typeof(DateTime))
            return DateTime.Parse(value.ToString()!);
        if (underlyingType == typeof(bool))
            return bool.Parse(value.ToString()!);
        if (underlyingType == typeof(int))
            return int.Parse(value.ToString()!);
        if (underlyingType == typeof(long))
            return long.Parse(value.ToString()!);
        if (underlyingType == typeof(decimal))
            return decimal.Parse(value.ToString()!);
        if (underlyingType == typeof(double))
            return double.Parse(value.ToString()!);
        if (underlyingType == typeof(float))
            return float.Parse(value.ToString()!);
        if (underlyingType == typeof(string))
            return value.ToString();

        throw new NotSupportedException($"Type '{underlyingType.Name}' is not supported for filtering.");
    }

    private static Expression BuildComparison(Expression propExpr, string op, object? value)
    {
        return op.ToLower() switch
        {
            "eq" => Expression.Equal(propExpr, Expression.Constant(value, propExpr.Type)),
            "neq" => Expression.NotEqual(propExpr, Expression.Constant(value, propExpr.Type)),
            "contains" => Expression.Call(propExpr, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, Expression.Constant(value, typeof(string))),
            "startswith" => Expression.Call(propExpr, typeof(string).GetMethod("StartsWith", new[] { typeof(string) })!, Expression.Constant(value, typeof(string))),
            "endswith" => Expression.Call(propExpr, typeof(string).GetMethod("EndsWith", new[] { typeof(string) })!, Expression.Constant(value, typeof(string))),
            _ => throw new NotSupportedException($"Operator '{op}' is not supported.")
        };
    }
}
