using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Write("Введіть математичний вираз: ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Помилка: порожній рядок.");
            return;
        }
        try
        {
            double result = EvaluateExpression(input);
            Console.WriteLine($"Відповідь програми: {result.ToString(CultureInfo.InvariantCulture)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка обчислення: {ex.Message}");
        }
    }
    static double EvaluateExpression(string expression)
    {
        List<double> numbers = new List<double>();
        List<char> operators = new List<char>();
        int i = 0;
        while (i < expression.Length)
        {
            if (char.IsWhiteSpace(expression[i]))
            {
                i++;
                continue;
            }
            if (char.IsDigit(expression[i]) ||
                ((expression[i] == '+' || expression[i] == '-') &&
                 numbers.Count == operators.Count &&
                 i + 1 < expression.Length &&
                 (char.IsDigit(expression[i + 1]) || expression[i + 1] == '.' || expression[i + 1] == ',')))
            {
                int start = i;
                if (expression[i] == '+' || expression[i] == '-')
                {
                    i++;
                }
                bool hasDot = false;
                while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.' || expression[i] == ','))
                {
                    if (expression[i] == '.' || expression[i] == ',')
                    {
                        if (hasDot)
                            throw new FormatException("Некоректний формат числа.");
                        hasDot = true;
                    }
                    i++;
                }
                string numStr = expression.Substring(start, i - start).Replace(',', '.');
                if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                {
                    throw new FormatException($"Не вдалося розпізнати число '{numStr}'.");
                }
                numbers.Add(number);
            }
            else if (expression[i] is '+' or '-' or '*' or '/')
            {
                if (numbers.Count <= operators.Count)
                {
                    throw new FormatException($"Неочікуваний оператор '{expression[i]}'.");
                }
                operators.Add(expression[i]);
                i++;
            }
            else
            {
                throw new ArgumentException($"Неприпустимий символ '{expression[i]}'.");
            }
        }
        if (numbers.Count == 0 || numbers.Count != operators.Count + 1)
        {
            throw new FormatException("Некоректний вираз.");
        }
        int idx = 0;
        while (idx < operators.Count)
        {
            char op = operators[idx];
            if (op == '*' || op == '/')
            {
                double left = numbers[idx];
                double right = numbers[idx + 1];
                if (op == '/' && right == 0)
                {
                    throw new DivideByZeroException("Ділення на нуль неможливе.");
                }
                double res = op == '*' ? left * right : left / right;
                numbers[idx] = res;
                numbers.RemoveAt(idx + 1);
                operators.RemoveAt(idx);
            }
            else
            {
                idx++;
            }
        }
        double total = numbers[0];
        for (int k = 0; k < operators.Count; k++)
        {
            total = operators[k] == '+' ? total + numbers[k + 1] : total - numbers[k + 1];
        }
        return total;
    }
}