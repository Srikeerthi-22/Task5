using System;
using System.Collections.Generic;
using System.Text;

namespace employ
{

    public static class RandomHelper
    {
        private static Random rand = new Random();

        // 1. Returns a random integer between min and max (inclusive)
        public static int randint(int min, int max)
        {
            return rand.Next(min, max + 1);   // max + 1 makes it inclusive
        }

        // 2. Returns a random double between min (inclusive) and max (exclusive)
        public static double randdouble(int min, int max)
        {
            return rand.NextDouble() * (max - min) + min;
            // gives: min <= x < max
        }
    }
}
