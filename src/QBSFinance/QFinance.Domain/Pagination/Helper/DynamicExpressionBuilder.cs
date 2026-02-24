using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace QFinance.Domain.Pagination.Helper
{
    public static class DynamicExpressionBuilder
    {
        public static Expression<Func<T, bool>> BuildEqualsExpression<T>(string propertyName, object value)
        {
            var parameter = Expression.Parameter(typeof(T), "x");

            // x.Property
            var property = Expression.PropertyOrField(parameter, propertyName);

            // Convert value to the property type
            var convertedValue = Convert.ChangeType(value, property.Type);
            var constant = Expression.Constant(convertedValue);

            // x.Property == value
            var equals = Expression.Equal(property, constant);

            return Expression.Lambda<Func<T, bool>>(equals, parameter);
        }

        public static Expression<Func<T, bool>> BuildSqlLikeExpression<T>(string propertyName, string value)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.PropertyOrField(parameter, propertyName);

            Expression body;

            // string → LIKE '%value%'
            if (property.Type == typeof(string))
            {
                var method = typeof(string)
                    .GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

                var constant = Expression.Constant(value, typeof(string));
                body = Expression.Call(property, method, constant);
            }
            // non-string → =
            else
            {
                var convertedValue = Convert.ChangeType(value, property.Type);
                var constant = Expression.Constant(convertedValue);
                body = Expression.Equal(property, constant);
            }

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }

        public static Expression BuildNestedSqlLikeExpression<T>(
        ParameterExpression parameter,
        string propertyPath,
        string value)
        {
            var properties = propertyPath.Split('.');
            Expression current = parameter;
            Type currentType = typeof(T);

            for (int i = 0; i < properties.Length; i++)
            {
                var prop = currentType.GetProperty(properties[i])
                    ?? throw new InvalidOperationException(
                        $"Property '{properties[i]}' not found on {currentType.Name}");

                // COLLECTION → JOIN via Any()
                if (typeof(System.Collections.IEnumerable).IsAssignableFrom(prop.PropertyType)
                    && prop.PropertyType != typeof(string))
                {
                    var elementType = prop.PropertyType.GetGenericArguments().First();
                    var anyParameter = Expression.Parameter(elementType, "y");

                    var innerPropName = properties[i + 1];
                    var innerProperty = elementType.GetProperty(innerPropName)
                        ?? throw new InvalidOperationException(
                            $"Property '{innerPropName}' not found on {elementType.Name}");

                    Expression innerBody;

                    if (innerProperty.PropertyType == typeof(string))
                    {
                        var contains = typeof(string)
                            .GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

                        innerBody = Expression.Call(
                            Expression.Property(anyParameter, innerProperty),
                            contains,
                            Expression.Constant(value)
                        );
                    }
                    else
                    {
                        var converted = Convert.ChangeType(value, innerProperty.PropertyType);
                        innerBody = Expression.Equal(
                            Expression.Property(anyParameter, innerProperty),
                            Expression.Constant(converted)
                        );
                    }

                    var lambda = Expression.Lambda(innerBody, anyParameter);

                    return Expression.Call(
                        typeof(Enumerable),
                        nameof(Enumerable.Any),
                        new[] { elementType },
                        Expression.Property(current, prop),
                        lambda
                    );
                }

                current = Expression.Property(current, prop);
                currentType = prop.PropertyType;
            }

            // FINAL PROPERTY
            if (currentType == typeof(string))
            {
                var contains = typeof(string)
                    .GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

                return Expression.Call(
                    current,
                    contains,
                    Expression.Constant(value)
                );
            }

            return Expression.Equal(
                current,
                Expression.Constant(Convert.ChangeType(value, currentType))
            );
        }

    }
}
