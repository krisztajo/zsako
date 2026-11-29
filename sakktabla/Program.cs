using System;

namespace sakktabla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.In.ReadToEnd();
            string[] sorok = input.Split(new[] {"\n", "\r\n"}, StringSplitOptions.RemoveEmptyEntries);
            int sotet = -1;
            int vilagos = -1;
            bool lehet = true;
            for (int i = 0; i < sorok.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    char aktmezo = sorok[i][j];
                    if (aktmezo != 'F')
                    {
                        if (sotet == -1 && aktmezo == 'S') sotet = (i + j) % 2;
                        else if (vilagos == -1 && aktmezo == 'V') vilagos = (i + j) % 2;
                        if (aktmezo == 'S')
                        {
                            if((i + j) % 2 != sotet)
                            {
                                lehet = false;
                                break;
                            }
                            if(vilagos != -1 && (i + j) % 2 == vilagos)
                            {
                                lehet = false;
                                break;
                            }
                        }
                        if (aktmezo == 'V')
                        {
                            if ((i + j) % 2 != vilagos)
                            {
                                lehet = false;
                                break;
                            }
                            if (sotet != -1 && (i + j) % 2 == sotet)
                            {
                                lehet = false;
                                break;
                            }
                        }

                    }
                }
            }
            Console.WriteLine(lehet ? "LEHETSEGES" : "LEHETETLEN");
        }
    }
}
