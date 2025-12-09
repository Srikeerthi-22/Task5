using System;

namespace employ
{
    public class Program
    {
        static void Main()
        {
            Emp cal = new Emp("Emmy", 50000);
            cal.DisplayAttribute();
            Stock stock1 = new Stock("Peter", "$", 1000, 1500);
            double change = stock1.getChangePercentage();

            Console.WriteLine($"The percentage change from Previous to current value: {change}");

            int rInt = RandomHelper.randint(1, 10);
            double rDouble = RandomHelper.randdouble(1, 10);

            Console.WriteLine($"Random Int: {rInt}");
            Console.WriteLine($"Random Double: {rDouble}");
        }
    }
}