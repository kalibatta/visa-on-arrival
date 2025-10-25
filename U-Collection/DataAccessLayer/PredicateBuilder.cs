using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using U_Collection.BusinessLogicLayer.DataLogic;

namespace U_Collection.DataAccessLayer
{
    public static class PredicateBuilder
    {
        public static Expression<Func<T, bool>> True<T>() { return f => true; }
        public static Expression<Func<T, bool>> False<T>() { return f => false; }

        public static Expression<Func<T, bool>> Or<T>( this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var secondBody = expr2.Body.Replace(expr2.Parameters[0], expr1.Parameters[0]);
            return Expression.Lambda<Func<T, bool>>
                  (Expression.OrElse(expr1.Body, secondBody), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> And<T>( this Expression<Func<T, bool>> expr1,  Expression<Func<T, bool>> expr2)
        {
            var secondBody = expr2.Body.Replace(expr2.Parameters[0], expr1.Parameters[0]);
            return Expression.Lambda<Func<T, bool>>
                  (Expression.AndAlso(expr1.Body, secondBody), expr1.Parameters);
        }

        public static Expression Replace(this Expression expression, Expression searchEx, Expression replaceEx)
        {
            return new ReplaceVisitor(searchEx, replaceEx).Visit(expression);
        }

        internal class ReplaceVisitor : ExpressionVisitor
        {
            private readonly Expression from, to;
            public ReplaceVisitor(Expression from, Expression to)
            {
                this.from = from;
                this.to = to;
            }
            public override Expression Visit(Expression node)
            {
                return node == from ? to : base.Visit(node);
            }
        }


        public static Expression<Func<T, bool>> BuildPredicate<T>(List<SearchParam> l) where T : class
        {
            var f = PredicateBuilder.True<T>();

            foreach (SearchParam x in l)
            {
                ParameterExpression param = Expression.Parameter(typeof(T), "p");
                PropertyInfo pi = typeof(T).GetProperty(x.Column);
                Expression p = Expression.MakeMemberAccess(param, pi);
                ConstantExpression val = IsNullable(pi, x.Value);
                Expression op = GetOperator(x.Operand, p, val);
                f = f.And(Expression.Lambda<Func<T, bool>>(op, new[] { param }));
            }

            return f;

        }

        private static ConstantExpression IsNullable(PropertyInfo pi, object val)
        {
            Type t = Nullable.GetUnderlyingType(pi.PropertyType);
            if (t != null)
                return Expression.Constant(val, pi.PropertyType == t ? t : pi.PropertyType);
            return Expression.Constant(Convert.ChangeType(val, pi.PropertyType), pi.PropertyType);
        }

        private static Expression GetOperator(string operand, Expression p, ConstantExpression val)
        {
            Expression operation = Expression.Equal(p, val);
            MethodInfo cust;
            switch (operand)
            {
                case "=": //Equal
                    operation = Expression.Equal(p, val);
                    break;
                case "!=": //Not Equal
                    operation = Expression.NotEqual(p, val);
                    break;
                case ">": //Greater Than
                    operation = Expression.GreaterThan(p, val);
                    break;
                case "<": //Lesser Than
                    operation = Expression.LessThan(p, val);
                    break;
                case ">=": //Greater Than or Equal
                    operation = Expression.GreaterThanOrEqual(p, val);
                    break;
                case "<=": //Lesser Than or Equal
                    operation = Expression.LessThanOrEqual(p, val);
                    break;
                case "in": //Contains
                    cust = typeof(string).GetMethod("Contains");
                    operation = Expression.Call(p, cust, val);
                    break;
                case "sw": //Contains
                    cust = typeof(string).GetMethods().AsQueryable().First(x => x.Name.StartsWith("StartsWith"));
                    operation = Expression.Call(p, cust, val);
                    break;
                case "ew": //Contains
                    cust = typeof(string).GetMethods().AsQueryable().First(x => x.Name.StartsWith("EndsWith"));
                    operation = Expression.Call(p, cust, val);
                    break;
                case "ot": //Contains
                    cust = typeof(string).GetMethod("Contains");
                    operation = Expression.Call(p, cust, val);
                    operation = Expression.Not(operation);
                    break;
                case "lk": //Like
                    cust = typeof(string).GetMethod("Contains");
                    operation = Expression.Call(p, cust, val);
                    break;
                case "nl": //Not Like
                    cust = typeof(string).GetMethod("Contains");
                    operation = Expression.Call(p, cust, val);
                    operation = Expression.Not(operation);
                    break;
            }
            return operation;
        }
    }
}
