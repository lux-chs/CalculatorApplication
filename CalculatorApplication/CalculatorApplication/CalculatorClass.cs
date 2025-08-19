using System;


public delegate T Formula<T>(T arg1, T arg2);
public class CalculatorClass
{
   
    public event Formula<double> CalculateEvent
    {
        add { Console.WriteLine("✅ Delegate added."); }
        remove { Console.WriteLine("❌ Delegate removed."); }
    }

    public CalculatorClass() { }

    public double GetSum(double a, double b) => a + b;
    public double GetDifference(double a, double b) => a - b;
    public double GetProduct(double a, double b) => a * b;
    public double GetQuotient(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("⚠️ Division by zero.");
            return double.NaN;
        }
        return a / b;
    }
}
