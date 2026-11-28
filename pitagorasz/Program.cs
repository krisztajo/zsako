using System.ComponentModel.Design;

namespace pitagorasz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string input = Console.In.ReadToEnd();
            string[] sorok = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
            int c = Convert.ToInt32(sorok[0].Split(" ")[1]);
            Console.WriteLine(c);
            string[] hosszak = sorok[1].Split(' ');
            Dictionary<int, int> befogok = new Dictionary<int, int>();
            int db = 0;
            foreach (string s in hosszak)
            {
                int oldal = Convert.ToInt32(s);
                if (befogok.ContainsKey(oldal)) befogok[oldal]++;
                else befogok[oldal] = 1;
                Console.WriteLine($" befogok {oldal}: {befogok[oldal]}");
            }
            for (int i = 1; i < c; i++)
            {
                if (befogok.ContainsKey(i))
                {
                    double b = Math.Sqrt((double)(c * c) - (double)(i * i));
                    Console.WriteLine($"a:{i} b:{b}");
                    if (double.IsInteger(b))
                    {
                        int egeszB = (int)b;
                        if (i == egeszB && befogok[i] > 1)
                        {
                            db += (befogok[i] * (befogok[i] - 1));
                        }
                        else if (befogok.ContainsKey(egeszB))
                        {
                            db += befogok[i] * befogok[egeszB];
                        }
                    }

                }

            }
            Console.WriteLine(db/2);
        }
    }
}
