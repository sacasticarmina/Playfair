using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Server;

namespace Playfair
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter key");
            string key = Console.ReadLine();
            Console.WriteLine("Enter message");
            string message = Console.ReadLine();
            string pairs = SeparateMessage(message);
            string table = TheTable(key);
            char[] encrypted = CheckTable(pairs, table);
            for (int i = 0; i < encrypted.Length; i += 2)
            {
                Console.Write((char)encrypted[i]);
                Console.Write((char)encrypted[i + 1]);
                Console.Write(" ");
            }
        }
        static string SeparateMessage(string message)//merge
        {
            char k;
            string text = "";
            char previous = '0';
            foreach (char c in message)
            {
                if (char.IsLetter(c))
                {
                    k = char.ToUpper(c);
                    if (previous == k)
                    {
                        text += 'X';
                        text += k;
                    }
                    else
                        text += k;
                    previous = k;
                }

            }
            if (text.Length % 2 == 1)
                text += 'X';
            return text;
        }
        static string TheTable(string key)//merge
        {
            string table = "";
            char k;
            string alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";
            bool[] used = new bool[25];
            for (int i = 0; i < 25; i++)
                used[i] = false;
            foreach (char c in key)
            {
                if (char.IsLetter(c))
                {
                    k = char.ToUpper(c);
                    for (int i = 0; i < 25; i++)
                        if (alphabet[i] == k && used[i] == false)
                        {
                            table += alphabet[i];
                            used[i] = true;
                        }
                }
            }
            while (table.Length < 25)
            {
                for (int i = 0; i < 25; i++)
                {
                    if (used[i] == false)
                    {
                        table += alphabet[i];
                        used[i] = true;
                    }
                }
            }
            return table;
        }

        static char[] CheckTable(string pairs, string table)
        {
            char[] encrypted = new char[pairs.Length];

            for (int i = 0; i < pairs.Length; i += 2)
            {
                char a = pairs[i];
                char b = pairs[i + 1];

                int posA = table.IndexOf(a);
                int posB = table.IndexOf(b);

                int rowA = posA / 5;
                int colA = posA % 5;
                int rowB = posB / 5;
                int colB = posB % 5;

                if (rowA == rowB)
                {
                    encrypted[i] = table[rowA * 5 + (colA + 1) % 5];
                    encrypted[i + 1] = table[rowB * 5 + (colB + 1) % 5];
                }
                else if (colA == colB)
                {
                    encrypted[i] = table[((rowA + 1) % 5) * 5 + colA];
                    encrypted[i + 1] = table[((rowB + 1) % 5) * 5 + colB];
                }
                else
                {
                    encrypted[i] = table[rowA * 5 + colB];
                    encrypted[i + 1] = table[rowB * 5 + colA];
                }
            }

            return encrypted;
        }
    }


    }
