using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace DiffX
{
    internal static class Differentiator
    {
        private static INode DifferentiateBinary(BinaryOperatioNode operation)
        {
            switch (operation.Op)
            {
                case BinaryOperationType.Add:
                case BinaryOperationType.Sub:
                {
                    // (u+v)' = u' + v' 
                    var uPrime = Differentiate(operation.Left);
                    var vPrime = Differentiate(operation.Right);
                    return new BinaryOperatioNode(uPrime, vPrime, operation.Op);
                }
                case BinaryOperationType.Mul:
                {
                    // (uv)' = u'v + v'u
                    var u = operation.Left;
                    var v = operation.Right;
                    var uPrime = Differentiate(u);
                    var vPrime = Differentiate(v);
                    return new BinaryOperatioNode(
                            new BinaryOperatioNode(uPrime, v, BinaryOperationType.Mul),
                            new BinaryOperatioNode(vPrime, u, BinaryOperationType.Mul),
                            BinaryOperationType.Add);
                }
                case BinaryOperationType.Div:
                {
                    // (u/v)' = (u'v - v'u)/v^2
                    var u = operation.Left;
                    var v = operation.Right;
                    var uPrime = Differentiate(u);
                    var vPrime = Differentiate(v);
                    BinaryOperatioNode vSquared = new(v, new NumberNode(2), BinaryOperationType.Exp);
                    return new BinaryOperatioNode(
                            new BinaryOperatioNode(
                                new BinaryOperatioNode(uPrime, v, BinaryOperationType.Mul),
                                new BinaryOperatioNode(vPrime, u, BinaryOperationType.Mul),
                                BinaryOperationType.Sub),
                            vSquared,
                            BinaryOperationType.Div);
                }
                case BinaryOperationType.Exp:
                {
                    // Constant exponent
                    // (u^n)' = u'nu^(n-1)
                    if (operation.Right is NumberNode)
                    {
                        var u = operation.Left;
                        var uPrime = Differentiate(u);
                        //BinaryOperatioNode uRaisedToNMinusOne = new(u, new NumberNode(operation.R)) 
                    }
                    throw new Exception("Non-constant exponents are not yet implemented");
                }
                default:
                    throw new Exception("Not implemented");
            }
        }

        private static INode DifferentiateUnary(UnaryOperationNode operation)
        {
            return new UnaryOperationNode(
                Differentiate(operation.Operand),
                operation.Op);
        }

        public static INode Differentiate(INode node)
        {
            return node.Type switch
            {
                NodeType.Number => new NumberNode(0.0),
                NodeType.Variable => new NumberNode(1.0),
                NodeType.BinaryOperation => DifferentiateBinary((BinaryOperatioNode)node),
                NodeType.UnaryOperation => DifferentiateUnary((UnaryOperationNode)node),
            };
        }
    }
}
