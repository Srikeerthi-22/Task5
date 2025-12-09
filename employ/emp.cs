using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace employ
{
    public class Emp
    {
        public decimal basicsal = 10;
        public decimal HRA;
        public decimal Gross;
        public decimal DA,tax,net;
        public string name;
        public Emp(string name,decimal basicsal)
        {
            this.name = name;
            this.basicsal = basicsal;
            HRA = (15m / 100m) * basicsal;
            DA = (10m / 100m) * basicsal;
            Gross = basicsal + HRA + DA;
            tax = (8m / 100m)* Gross;
            net = Gross - tax;
        }
        public void DisplayAttribute()
        {
            Console.WriteLine($"the name is {this.name}");
            Console.WriteLine($"Their Basic salary is {this.basicsal}");
            Console.WriteLine($"The hra is {HRA}");
            Console.WriteLine($"The DA is {DA}");
            Console.WriteLine($"Gross Salary is {Gross}");
            Console.WriteLine($"Tax is {tax}");
            Console.WriteLine($"The Net salary is {net}");
        }
        

    }
}
