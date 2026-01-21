using System;


namespace String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string S = "Carlos Costa";

            Console.WriteLine($"Length{S.Length}");

            Console.WriteLine($"Substring: {S.Substring(0,6)}");

            Console.WriteLine($"TO Lower: {S.ToLower()}");

            Console.WriteLine($"To Upper: {S.ToUpper()}");

            Console.WriteLine($"Charater at position 2: {S[1]}");

            Console.WriteLine($"Inserting dd at the 2nd index: {S.Insert(1, "dd")}");

            Console.WriteLine($"Replace the C with the r: {S.Replace("c", "r")}");

            Console.WriteLine($"Index of the first a: {S.IndexOf("a")}");

            Console.WriteLine($"Is the string contains s: {S.Contains("s")}");

            Console.WriteLine($"Is the string contains x: {S.Contains("x")}");

            Console.WriteLine($"The last index of the letter s: {S.LastIndexOf("s")}");

            string S1 = "Carlos,Ricardo,Karla";

            string[] Family = S1.Split(',');

            Console.WriteLine($"First family member: {Family[0]}");

            Console.WriteLine($"Second family member: {Family[1]}");

            Console.WriteLine($"Third family member: {Family[2]}");

            string S3 = "  Carlos Costa ";

            Console.WriteLine(S3.Trim());

            Console.WriteLine(S3.TrimStart());  

            Console.WriteLine(S3.TrimEnd());

            // string interpolation

            string FullFamily = $"Mr.{Family[0]} , Mr.{Family[1]}, and Mrs.{Family[2]}";

            Console.WriteLine(FullFamily);  


            Console.ReadKey();  
        }
    }
}
