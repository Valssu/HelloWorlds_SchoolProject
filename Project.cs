using System;
using System.Timers;

namespace Program;

public class ProgramProject
{

    static void Main(string[] args)
    {
        
        List<int> worlds = new List<int>();
        List<string> wThatGreetedYou = new List<string>();


        Console.WriteLine("Welcome to the World Greeting Program!");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Menu(worlds, wThatGreetedYou);
    }


    static void Menu(List<int> worlds, List<string> wThatGreetedYou)
    {
        // Menu options
        Console.WriteLine("Menu: Choose an option: 1-4 and write the number of your choice.");
        Console.WriteLine("1. Greet a World");
        Console.WriteLine("2. View greeted Worlds");
        Console.WriteLine("3. View worlds that have greeted you");
        Console.WriteLine("4. Exit");
        switch (Console.ReadLine())
        {
            case "1":
                GreetWorld(worlds, wThatGreetedYou);
                break;
            case "2":
                GreetedWorlds(worlds, wThatGreetedYou);
                break;
            case "3":
                worldsThatGreetedYou(wThatGreetedYou, worlds);
                break;
            case "4":
                Console.WriteLine("Exiting the program. Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid choice. Please choose a valid option.");
                break;
        }

    }

    static async Task timer(int chosenWorld, List<string> wThatGreetedYou)
    {
        int randomValue = Random.Shared.Next(1, 4); // Generates a random number between 1 and 3
        string message = randomValue switch //Geberates a message based on the random number generated
        {
            //Options for responses
            1 => $"World_{chosenWorld} has greeted you back!",
            2 => $"World_{chosenWorld} is busy and cannot greet you back right now.",
            3 => $"World_{chosenWorld} has ignored your greeting.",

            _ => $"World_{chosenWorld} has no response."                //Default
        };
        await Task.Delay(5000); // Wait for 5 seconds
        
        wThatGreetedYou.Add(message); 
    }

    static void GreetWorld(List<int> worlds, List<string> wThatGreetedYou)
    {
        int chosenWorld = 0;                                                //Variable that stores the users World number

        Console.WriteLine("Greet a World beyond your own!");

        Console.WriteLine("Choose a World from 1-100 to greet:");
        chosenWorld = Convert.ToInt32(Console.ReadLine());                  //Player number input
        if (chosenWorld < 1 || chosenWorld > 100)                          // Check if number is valid 1-100
        {
            Console.WriteLine("Invalid choice. Please choose a World between 1 and 100.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();             
            Menu(worlds, wThatGreetedYou);                                                   //Returns to the menu
            
        }
        else
        {
            Console.WriteLine($"Hello World_{chosenWorld}!");               //Greets the chosen World
            worlds.Add(chosenWorld);                                        //Adds the world to a list of greeted worlds

            Console.WriteLine($"Wait for World_{chosenWorld} to greet you back! (5 seconds)");
            Task.Run(() => timer(chosenWorld, wThatGreetedYou));


            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();                                   
            Menu(worlds, wThatGreetedYou);                                                   //Returns to the menu

        }
    }
    static void GreetedWorlds(List<int> worlds, List<string> wThatGreetedYou)
    {
        Console.WriteLine("Greeted Worlds:");
        if (worlds.Count == 0)                                              //error message if no worlds greeted and the user is returned to the menu
        {
            Console.WriteLine("You haven't greeted any worlds yet.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(); 
            Menu(worlds, wThatGreetedYou);                                                   //Returns to the menu
        }
        else
        {
            foreach (int world in worlds)                                   //Loops through the greeted worlds
            {
                Console.WriteLine($"World_{world}");
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Menu(worlds, wThatGreetedYou);                                                   // Returns to the menu
        }
    }
    static void worldsThatGreetedYou(List<string> wThatGreetedYou, List<int> worlds)
    {
        Console.WriteLine("Worlds that have greeted you:");     
        if (wThatGreetedYou.Count == 0)
        {   
            Console.WriteLine("No worlds have greeted you yet.");               // error message if no worlds have greeted you yet.
        }
        else
        {
            foreach (string message in wThatGreetedYou)
            {
                Console.WriteLine(message);            // Shows the worlds that have greeted you
            }
        }
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Menu(worlds, wThatGreetedYou);                                                   // Returns to the menu
    }


}
