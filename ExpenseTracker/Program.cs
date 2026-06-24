// 
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Channels;


//--------------------------------
//    Main Of Program
//   Starting the program
//--------------------------------


//Defining variables
int? option;
decimal monthlyBudget = 0.0m;
decimal? totalExpence = 0.0m;

decimal? totalExpenseOfFood = 0.0m;
decimal? totalExpenseOfUtilities = 0.0m;
decimal? totalExpenseOfTransport = 0.0m;
decimal? totalExpenseOfEntertainment = 0.0m;
decimal? totalExpenseOfOthers = 0.0m;


int numberOfFood = 0;
int numberOfUtilities = 0;
int numberOfTransport = 0;
int numberOfEntertainment = 0;
int numberOfOthers = 0;




Console.Clear();

Console.WriteLine();
Console.WriteLine();

//Header of program
Console.WriteLine("                                -----------------------------------------------------");
Console.WriteLine("                                |               Budget Expense Tracker               |");
Console.WriteLine("                                |                                                    |");
Console.WriteLine("                                -----------------------------------------------------");



//The main loop of the program
while (true)
{
    Console.WriteLine();
    Console.WriteLine();

    //Printing the main menu

    Console.WriteLine($"1) Add an expence   2) View summery    3) Set mountly budget   4) Exit");
    Console.WriteLine();
    Console.WriteLine();
    Console.Write($"Select between 1 and 4 to continue: ");
    option = int.TryParse(Console.ReadLine(), out int result) ? result : (int?)null;
    if (option == null || option < 1 || option > 4)
    {
        Console.Write($"Please select between 1 to 4 from menu: ");
        continue;
    }
    switch (option)
    {
        case 1: AddExpence(); break;
        case 2: ViewSummery(); break;
        case 3: SetMountlyBudget(); break;
        case 4: Exit(); break;
    }

}



//--------------------------------
//    1. Adding an expence method
//--------------------------------

void AddExpence()
{
    Console.WriteLine("AddExpence");
    return;
}


//----------------------------
//   2.Viewing the summery method
//----------------------------
void ViewSummery()
{

    Console.WriteLine("ViewSummery");
    return;
}



//------------------------------------
//    3. Setting the mountly budget method
//------------------------------------

void SetMountlyBudget()
{
    Console.WriteLine("SetMountlyBudget");
    return;
}



//---------------------------------
//    4. Exiting the program method
//---------------------------------
//
void Exit()
{
    Environment.Exit(0);

}



