using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace DiffX
{
    internal static class Differentiator
    {
        private static BinaryOperationNode DifferentiateBinary(BinaryOperationNode operation)
        {
            var u = operation.Left;
            var v = operation.Right;
            var uPrime = Differentiate(u);
            var vPrime = Differentiate(v);

            switch (operation.Op)
            {
                case BinaryOperationType.Add:
                case BinaryOperationType.Sub:
                {
                    // (u+v)' = u' + v' 
                    return new BinaryOperationNode(uPrime, vPrime, operation.Op);
                }
                case BinaryOperationType.Mul:
                {
                    // (uv)' = u'v + v'u
                    return new BinaryOperationNode(
                            new BinaryOperationNode(uPrime, v, BinaryOperationType.Mul),
                            new BinaryOperationNode(vPrime, u, BinaryOperationType.Mul),
                            BinaryOperationType.Add);
                }
                case BinaryOperationType.Div:
                {
                    // (u/v)' = (u'v - v'u)/v^2
                   
                    BinaryOperationNode vSquared = new(v, new NumberNode(2.0), BinaryOperationType.Exp);
                    return new BinaryOperationNode(
                            new BinaryOperationNode(
                                new BinaryOperationNode(uPrime, v, BinaryOperationType.Mul),
                                new BinaryOperationNode(vPrime, u, BinaryOperationType.Mul),
                                BinaryOperationType.Sub),
                            vSquared,
                            BinaryOperationType.Div);
                }
                case BinaryOperationType.Exp:
                {
                    // Constant exponent
                    // (u^n)' = u'nu^(n-1)

                    if (operation.Right is NumberNode right)
                    {
                        BinaryOperationNode uRaisedToNMinusOne = new(
                            u, 
                            new BinaryOperationNode(right, new NumberNode(1.0), BinaryOperationType.Sub),
                            BinaryOperationType.Exp);
                        BinaryOperationNode nTimesURaisedToNMinusOne = new(right, uRaisedToNMinusOne, BinaryOperationType.Mul);
                        return new BinaryOperationNode(uPrime, nTimesURaisedToNMinusOne, BinaryOperationType.Mul);
                    }
                    // Function exponent
                    // (u^v)' = (u^v)(vu'/u + v'ln(u))

                    BinaryOperationNode uToTheV = new(u, v, BinaryOperationType.Exp);
                    BinaryOperationNode vUPrime = new(v, uPrime, BinaryOperationType.Mul);
                    BinaryOperationNode vUPrimeOverU = new(vUPrime, u, BinaryOperationType.Div);
                    FunctionNode lnU = new(Function.Ln, u, Functions.Get(Function.Ln));
                    BinaryOperationNode vPrimeLnU = new(vPrime, lnU, BinaryOperationType.Mul);
                    BinaryOperationNode rightSideSum = new(vUPrimeOverU, vPrimeLnU, BinaryOperationType.Add);
                    return new BinaryOperationNode(uToTheV, rightSideSum, BinaryOperationType.Mul);
                }
                default:
                    throw new NotImplementedException();
            }
        }

        private static INode DifferentiateFunction(FunctionNode function)
        { 
            switch (function.Name)
            {
                // ln(u) = u'/u
                case Function.Ln:
                    var fPrime = Differentiate(function.Argument);
                    return new BinaryOperationNode(fPrime, function.Argument, BinaryOperationType.Div);
                default:
                    throw new NotImplementedException();
            }
        }

        private static UnaryOperationNode DifferentiateUnary(UnaryOperationNode operation) 
            => new(Differentiate(operation.Operand), operation.Op);

        public static INode Differentiate(INode node)
        {
            return node.Type switch
            {
                NodeType.Number => new NumberNode(0.0),
                NodeType.Variable => new NumberNode(1.0),
                NodeType.Function => DifferentiateFunction((FunctionNode)node),
                NodeType.BinaryOperation => DifferentiateBinary((BinaryOperationNode)node),
                NodeType.UnaryOperation => DifferentiateUnary((UnaryOperationNode)node),
                _ => throw new NotImplementedException(),
            };
        }
    }
}
