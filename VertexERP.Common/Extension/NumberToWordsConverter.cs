using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Common.Extension
{
    public static class NumberToWordsConverter
    {
        private static readonly string[] Ones =
    {
        "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"
    };

        private static readonly string[] Teens =
        {
        "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
    };

        private static readonly string[] Tens =
        {
        "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
    };

        private static readonly string[] Thousands = { "", "Thousand", "Million", "Billion", "Trillion" };

        public static string ConvertToWords(int number)
        {
            if (number == 0)
                return "Zero";

            if (number < 0)
                return "Minus " + ConvertToWords(Math.Abs(number));

            string words = "";

            for (int i = 0; number > 0; i++)
            {
                if (number % 1000 != 0)
                {
                    words = ConvertHundreds((int)(number % 1000)) + Thousands[i] + " " + words;
                }
                number /= 1000;
            }

            return words.Trim();
        }

        private static string ConvertHundreds(int number)
        {
            string result = "";

            if (number >= 100)
            {
                result += Ones[number / 100] + " Hundred ";
                number %= 100;
            }

            if (number >= 10 && number <= 19)
            {
                result += Teens[number % 10] + " ";
            }
            else if (number >= 20)
            {
                result += Tens[number / 10] + " ";
                number %= 10;
            }

            if (number >= 1 && number <= 9)
            {
                result += Ones[number] + " ";
            }

            return result;
        }
    }
}
