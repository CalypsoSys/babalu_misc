using System;
using System.Linq;
using ConsoleAppExpr;

const string input = "(red OR blue) AND round";
var expression = new ExpressionCtl(input);
string[] expected = { "red", "blue", "OR", "round", "AND", "DONE" };
if (expression.Errors.Length != 0 || !expression.Stack.SequenceEqual(expected))
    throw new InvalidOperationException("Unexpected parser output.");
if (new ExpressionCtl("\"unterminated").Errors.Length == 0)
    throw new InvalidOperationException("Missing quote was not detected.");

Console.WriteLine(input);
Console.WriteLine(string.Join(" ", expression.Stack));
