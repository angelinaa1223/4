using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.Write("Введіть вираз (через пробіл): ");
        string input = Console.ReadLine(); 
        List<string> tokens = new List<string>(input.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] == "*" || tokens[i] == "/")
            {
                double left = double.Parse(tokens[i - 1]);  // число зліва від знаку
                double right = double.Parse(tokens[i + 1]); // число справа від знаку
                double res = 0;
                if (tokens[i] == "*") res = left * right;
                if (tokens[i] == "/") res = left / right;
                tokens[i - 1] = res.ToString();
                tokens.RemoveAt(i); 
                tokens.RemoveAt(i);
                
                i--; 
            }
        }
        double total = double.Parse(tokens[0]);
        for (int i = 1; i < tokens.Count; i += 2)
        {
            string op = tokens[i];
            double nextNum = double.Parse(tokens[i + 1]);
            if (op == "+") total += nextNum;
            if (op == "-") total -= nextNum;
        }
        Console.WriteLine($"Відповідь програми: {total}");
    }
}
