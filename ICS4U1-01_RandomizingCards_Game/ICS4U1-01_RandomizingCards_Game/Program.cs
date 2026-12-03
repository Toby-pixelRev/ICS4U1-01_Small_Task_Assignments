using System;
using System.Collections.Generic;
using System.IO;
namespace ICS4U1_01_RandomizingCards_Game
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                             Randomizing Cards Program");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            StreamReader myCardTextfile = new StreamReader("Cards_List_Choices.txt");
            var cardsList = new List<string>();
            string currentcard = "";
            while (currentcard != null)
            {
                currentcard = myCardTextfile.ReadLine();
                if (currentcard != null)
                {
                    cardsList.Add(currentcard);
                }
            }
            myCardTextfile.Close();

            foreach (string card in cardsList)
            {
            Console.WriteLine(card);
            }
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                             Randomizing Cards Program");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            Console.WriteLine("Welcome to Randomizing Cards Program. This program is designed to give the user a randomized set of cards");
            Console.WriteLine("Press any key to continue to and begin the program ");
            string username = Console.ReadLine();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                             Randomizing Cards Program");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
            Console.WriteLine("Thank you for your patience, "+ username + ". Here are your set of cards.");
            string[] randomizedCards = { "", "", "", "", "", "", "", "", "", "" };
            int fillcardspot = 0;
            Random box = new Random();

            //CODE TO CHOOSE RANDOM CARDS
            while (fillcardspot < randomizedCards.Length)
            {
                int num = box.Next(0, cardsList.Count);
                if (cardsList[num] != "card already given")
                {
                    randomizedCards[fillcardspot] = cardsList[num];
                    cardsList[num] = "card already given";
                    fillcardspot++;
                }
            }
            myCardTextfile.Close();

            foreach (string cardtype in randomizedCards)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(cardtype);
            }
            Console.ReadKey();
            }
        }
    }
