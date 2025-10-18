﻿using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
namespace Pac_ManEasy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding =Encoding.UTF8; 
          


                string[] sorok =
                {
            "┌─────────┬─────────┐",
            "│.........│.........│",
            "│.───.───.│.───.───.│",
            "│...................│",
            "│.───.│.──┬──.│.───.│",
            "│.....│...│...│.....│",
            "├───┐.├──.│.──┤.┌───┤",
            "│   │.│...G...│.│   │",
            "├───┘.│.┌   ┐.│.└───┤",
            "│.......│GGG│.......│",
            "├───┐.│.└───┘.│.┌───┤",
            "│   │...........│   │",
            "├───┘.│.──┬──.│.└───┤",
            "│.........│.........│",
            "│.──┐.───.│.───.┌──.│",
            "│...│.....P.....│...│",
            "├──.│.│.──┬──.│.│.──┤",
            "│.....│...│...│.....│",
            "│. ───┴──.│.──┴────.│",
            "│...................│",
            "└───────────────────┘"
        };

                int mag = sorok.Length;
                int szel = sorok[0].Length;
                char[,] palya = new char[mag, szel];

                int pacX = 0, pacY = 0, pontszam = 0;
                List<int> szellemX = new List<int>();
                List<int> szellemY = new List<int>();
                List<int> szellemLassitas = new List<int>();
                List<int> szellemSzamlalo = new List<int>();

                for (int y = 0; y < mag; y++)
                {
                    for (int x = 0; x < szel; x++)
                    {
                        char c = sorok[y][x];
                        if (c == 'P')
                        {
                            pacX = x; pacY = y;
                            palya[y, x] = '.';
                        }
                        else if (c == 'G')
                        {
                            szellemX.Add(x);
                            szellemY.Add(y);
                            szellemLassitas.Add(6);
                            szellemSzamlalo.Add(0);
                            palya[y, x] = '.';
                        }
                        else
                        {
                            palya[y, x] = c;
                        }
                    }
                }

                Console.CursorVisible = false;
                Random rnd = new Random();

                while (true)
                {
                    Console.SetCursorPosition(0, 0);

                    // --- Pac-Man mozgása ---
                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;
                        int ujX = pacX, ujY = pacY;

                        if (key == ConsoleKey.UpArrow) ujY--;
                        else if (key == ConsoleKey.DownArrow) ujY++;
                        else if (key == ConsoleKey.LeftArrow) ujX--;
                        else if (key == ConsoleKey.RightArrow) ujX++;

                        if (ujY >= 0 && ujY < mag && ujX >= 0 && ujX < szel)
                        {
                            char c = palya[ujY, ujX];
                            if (c != '│' && c != '─' && c != '┌' && c != '┐' && c != '└' && c != '┘' && c != '┴')
                            {
                                if (c == '.')
                                {
                                    pontszam++;
                                    palya[ujY, ujX] = ' ';
                                }
                                pacX = ujX;
                                pacY = ujY;
                            }
                        }
                    }

                    // --- Szellemek mozgása ---
                    for (int i = 0; i < szellemX.Count; i++)
                    {
                        szellemSzamlalo[i]++;
                        if (szellemSzamlalo[i] >= szellemLassitas[i])
                        {
                            szellemSzamlalo[i] = 0;
                            int[] dx = { 0, 1, 0, -1 };
                            int[] dy = { -1, 0, 1, 0 };
                            int irany = rnd.Next(4);

                            int ujX = szellemX[i] + dx[irany];
                            int ujY = szellemY[i] + dy[irany];

                            if (ujY >= 0 && ujY < mag && ujX >= 0 && ujX < szel)
                            {
                                char c = palya[ujY, ujX];
                                if (c != '│' && c != '─' && c != '┌' && c != '┐' && c != '└' && c != '┘' && c != '┴')
                                {
                                    szellemX[i] = ujX;
                                    szellemY[i] = ujY;
                                }
                            }
                        }
                    }

                    // --- Kirajzolás ---
                    for (int y = 0; y < mag; y++)
                    {
                        for (int x = 0; x < szel; x++)
                        {
                            bool rajzolt = false;

                            // Pac-Man kirajzolása
                            if (x == pacX && y == pacY)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write('☻');
                                rajzolt = true;
                            }

                            // Szellem kirajzolása
                            if (!rajzolt)
                            {
                                for (int i = 0; i < szellemX.Count; i++)
                                {
                                    if (x == szellemX[i] && y == szellemY[i])
                                    {
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.Write('☺');
                                        rajzolt = true;
                                        break;
                                    }
                                }
                            }

                            if (!rajzolt)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write(palya[y, x]);
                            }
                        }
                        Console.WriteLine();
                    }

                    Console.ResetColor();
                    Console.WriteLine("Pontszám: " + pontszam);

                    // --- Ütközés ellenőrzés ---
                    bool elkapva = false;
                    for (int i = 0; i < szellemX.Count; i++)
                    {
                        if (szellemX[i] == pacX && szellemY[i] == pacY)
                        {
                            elkapva = true;
                            break;
                        }
                    }

                    if (elkapva)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nA szellem elkapta Pac-Mant! Játék vége!");
                        break;
                    }

                    // --- Ellenőrzés, maradt-e pont ---
                    bool vanPont = false;
                    for (int y = 0; y < mag; y++)
                    {
                        for (int x = 0; x < szel; x++)
                        {
                            if (palya[y, x] == '.')
                            {
                                vanPont = true;
                                break;
                            }
                        }
                        if (vanPont) break;
                    }

                    if (!vanPont)
                    {
                        Console.WriteLine("\nA pálya vége!");
                        break;
                    }

                    Thread.Sleep(40);
                }

                Thread.Sleep(1000);
            }
        }

    }
