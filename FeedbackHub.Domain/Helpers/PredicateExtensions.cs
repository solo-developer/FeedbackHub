using System.Linq.Expressions;

namespace FeedbackHub.Domain.Helpers
{
    /// <summary>Combines conditions into one that the database can run.</summary>
    internal static class PredicateExtensions
    {
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
            Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left.Body, BodyOf(right, left.Parameters[0])), left.Parameters);

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
            Expression.Lambda<Func<T, bool>>(Expression.OrElse(left.Body, BodyOf(right, left.Parameters[0])), left.Parameters);

        public static Expression<Func<T, bool>> Not<T>(this Expression<Func<T, bool>> condition) =>
            Expression.Lambda<Func<T, bool>>(Expression.Not(condition.Body), condition.Parameters);

        private static Expression BodyOf<T>(Expression<Func<T, bool>> condition, ParameterExpression parameter) =>
            new ReplaceParameter(condition.Parameters[0], parameter).Visit(condition.Body);

        private sealed class ReplaceParameter : ExpressionVisitor
        {
            private readonly ParameterExpression _from, _to;
            public ReplaceParameter(ParameterExpression from, ParameterExpression to) => (_from, _to) = (from, to);
            protected override Expression VisitParameter(ParameterExpression node) => node == _from ? _to : node;
        }
    }
}
