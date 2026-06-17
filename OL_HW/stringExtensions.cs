using System;
using System.Collections.Generic;
using System.Text;

namespace OL_HW
{
    public static class StringExtensions
    {
        public static int CountVowels(this string text)
        {
            int count = 0;

            foreach (char c in text.ToLower())
            {
                if (c == 'a' ||
                   c == 'e' ||
                   c == 'i' ||
                   c == 'o' ||
                   c == 'u')

    
                {

                    count++;
                }
            }


            return count;
        }
    }
}
