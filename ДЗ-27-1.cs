using System;

class BracketValidator
{
    private const char OpeningBracket = '(';
    private const char ClosingBracket = ')';

    static void Main()
    {
        string[] testExpressions = {
            "(()(()))",
            "(()",
            "())",
            ")(",
            "(()))(()",
            "()",
            "(())()"
        };

        foreach (string expression in testExpressions)
        {
            ValidateBracketExpression(expression);
        }
    }

    static void ValidateBracketExpression(string expression)
    {
        int currentDepth = 0;
        int maxDepth = 0;
        bool isValid = true;

        foreach (char symbol in expression)
        {
            if (symbol == OpeningBracket)
            {
                currentDepth++;

                if (currentDepth > maxDepth)
                {
                    maxDepth = currentDepth;
                }
            }
            else if (symbol == ClosingBracket)
            {
                currentDepth--;

                if (currentDepth < 0)
                {
                    isValid = false;
                    break;
                }
            }
        }

        if (currentDepth != 0)
        {
            isValid = false;
        }

        DisplayValidationResult(expression, isValid, maxDepth);
    }

    static void DisplayValidationResult(string expression, bool isValid, int maxDepth)
    {
        if (isValid)
        {
            Console.WriteLine($"Выражение '{expression}' - КОРРЕКТНОЕ, максимальная глубина: {maxDepth}");
        }
        else
        {
            Console.WriteLine($"Выражение '{expression}' - НЕКОРРЕКТНОЕ");
        }
    }
}