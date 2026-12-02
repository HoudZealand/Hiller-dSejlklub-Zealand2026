using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private static string mainMenuChoices = "\t1.-----\n\t" +
                                                "2.-----\n\t" +
                                                "3.-----\n\t" +
                                                "Q.Afslut\n\n\t" +
                                                "Indtast valg:";
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }
        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        // -----
                        Console.WriteLine("Valg 1");
                        
                        break;
                    case "2":
                        // -----
                        Console.WriteLine("Valg 2");
                        
                        break;
                    case "3":
                        // -----
                        Console.WriteLine("Valg 3");
                        
                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..4 eller q for afslut");
                        break;
                }
                theChoice = ReadChoice(mainMenuChoices);
            }
        }

    }

}
