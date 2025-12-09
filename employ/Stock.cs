using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace employ
{
    public class Stock
    {
        public string name;
        public string symbol;
        public double p_price;
        public double c_price;
        public Stock(string name, string symbol, double p_price, double c_price)
        {
            this.name=name;
            this.symbol = symbol;
            this.p_price = p_price;
            this.c_price = c_price;
        }

        public int getChangePercentage()
        {
            return (int) (((c_price - p_price) / p_price) * 100);
        }
        
    }
    
}
