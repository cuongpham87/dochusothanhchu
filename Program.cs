using System;

class Program
{
    static string[] ones = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
                            "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
                            "seventeen", "eighteen", "nineteen" };

    static string[] tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

    static string NumberToWords(int num)
    {
        if (num == 0)
            return "zero";

        if (num < 0)
            return "minus " + NumberToWords(Math.Abs(num));

        string words = "";

        if ((num / 1000000) > 0)
        {
            words += NumberToWords(num / 1000000) + " million ";
            num %= 1000000;
        }

        if ((num / 1000) > 0)
        {
            words += NumberToWords(num / 1000) + " thousand ";
            num %= 1000;
        }

        if ((num / 100) > 0)
        {
            words += NumberToWords(num / 100) + " hundred ";
            num %= 100;
            if (num > 0)
                words += "and ";
        }

        if (num > 0)
        {
            if (num < 20)
                words += ones[num];
            else
            {
                words += tens[num / 10];
                if ((num % 10) > 0)
                    words += " " + ones[num % 10];
            }
        }

        return words.Trim();
    }

    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        Console.WriteLine("In words: " + NumberToWords(number));
    }
}
