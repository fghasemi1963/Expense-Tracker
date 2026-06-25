// 
using ExpenseTracker;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Channels;


//--------------------------------------------
// Full name : Fariborz Ghasemi
// student number : N01097059
//--------------------------------------------



//--------------------------------
//    Main Of Program
//   Starting the program
//--------------------------------


//Defining variables
int? option;
decimal monthlyBudget = 0.0m;
decimal currentBudget = 0.0m;
decimal? totalExpence = 0.0m;

decimal? totalExpenseOfFood = 0.0m;
decimal? totalExpenseOfUtilities = 0.0m;
decimal? totalExpenseOfTransport = 0.0m;
decimal? totalExpenseOfEntertainment = 0.0m;
decimal? totalExpenseOfOthers = 0.0m;
decimal monthlyLimit = 100.00m; // Because you didnt identify this field I suppose it $100.00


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
    //I force person must be assign budget before assigning expense 
    //So i use gaurd clause here 
    if (monthlyBudget <= 0)
    {
        Console.WriteLine();
        Console.WriteLine("Please at first assign your budget");
        return;
    }

    //variables definition 
    string? exDate;
    string? category;
    decimal amount;
    bool flag = true;


    //Header prompt
    Console.WriteLine();
    Console.WriteLine("> 1");
    Console.WriteLine($"Please enter amount, category (Food, Transport, Utilities, Entertainment, Others)");
    Console.WriteLine($"and date (yyyy-MM-dd).");
    Console.WriteLine();
    while (true)
    {
        //Start to get the data
        //Getting amount
        Console.Write($"Amount: ");
        while (true)
        {
            try
            {
                bool result = decimal.TryParse(Console.ReadLine(), out amount);
                if (!result)
                {
                    throw new FormatException("Please enter a valid number");
                }

                amount = BudgetRules.ValidateAmount(amount);
                totalExpence += amount; // Adding to totalexpence
                currentBudget -= amount; // Decreasing of monthly amount
                break;

            }
            catch (InvalidExpenseException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
                Console.Write($"Amount: ");
                continue;
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
                Console.Write($"Amount: ");
                continue;
            }

        }// inner loop


        //Getting category
        flag = true;
        Console.Write("Category (Food, Transport, Utilities, Entertainment, Others): ");
        while (true)
        {
            try
            {
                string _category = Console.ReadLine().ToLower();
                category = BudgetRules.NormalizeCategory(_category);
                switch (category)
                {
                    case "Food":
                        numberOfFood++; totalExpenseOfFood += amount; break;
                    case "Transport":
                        numberOfTransport++; totalExpenseOfTransport += amount; break;
                    case "Utilities":
                        numberOfUtilities++; totalExpenseOfUtilities += amount; break;
                    case "Entertainment":
                        numberOfEntertainment++; totalExpenseOfEntertainment += amount; break;
                    case "Other":
                        numberOfOthers++; totalExpenseOfOthers += amount; break;

                };
                break;

            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Invalid category");
                Console.WriteLine();
                Console.Write("Category(Food, Transport, Utilities, Entertainment, Others): ");
                flag = false;
                continue;
            }

        } //inner loop

        ////Getting date
        Console.WriteLine();
        Console.Write($"Date (bank = today): ");

        while (true)
        {
            exDate = Console.ReadLine();
            if (string.IsNullOrEmpty(exDate))
            {
                exDate = DateTime.Now.ToString("yyyy-MM-dd");
                break;
            }
            if (DateTime.TryParseExact(exDate, "yyyy-MM-dd",
              CultureInfo.InvariantCulture, DateTimeStyles.None
              , out DateTime date))
            {
                break; //Going out of inner loop
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid date format. Please enter date in YYYY-MM-DD format.");
                Console.WriteLine();

                Console.Write($"Date (bank = today): ");
                continue;
            }
        }

        //Checking for size and set it
        string size = BudgetRules.ClassifyAmount(amount);
        var amount_ = BudgetRules.FormatCurrency(amount);
        var remaning_ = BudgetRules.FormatCurrency(currentBudget);
        var monthlyBudget_ = BudgetRules.FormatCurrency(monthlyBudget);

        //Report 
        Console.WriteLine();
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"{"Recorded: ",20} {amount_} | {category} | {exDate}");
        Console.WriteLine();
        Console.WriteLine($"{"Size band: ",20} {size}");
        Console.WriteLine();
        Console.WriteLine($"{"Budget: ",20} {remaning_} remaining of {monthlyBudget_}");

        return;
    }// outer loop
}

//----------------------------
//   2.Viewing the summery method
//----------------------------
void ViewSummery()
{
    Console.WriteLine();
    Console.WriteLine("> 2");
    Console.WriteLine();
    string? msgAve;

    //Number of expense
    var numberOfExpenses = numberOfFood + numberOfUtilities + numberOfTransport + numberOfEntertainment + numberOfOthers;

    //Average of expense
    try
    {
        var averageOfExpense = totalExpence / numberOfExpenses;
        var averageOfExpense_ = BudgetRules.FormatCurrency((averageOfExpense ?? 0));
        msgAve = $"{"Average of expense: ",-25}{averageOfExpense_,15}";
    }
    catch (DivideByZeroException)
    {
        msgAve = $"{"Average of expense:",-25}{0,15:C2}";
    }

    //highest expense
    var maxExpense = Math.Max(Math.Max((totalExpenseOfFood ?? 0), (totalExpenseOfUtilities ?? 0)),
              Math.Max(Math.Max((totalExpenseOfTransport ?? 0), (totalExpenseOfEntertainment ?? 0))
                                                               , (totalExpenseOfOthers ?? 0)));

    //Using the BudgetRules and its methods for formatting and computing fields
    //Number of total expenses
    var numberOfExpence = numberOfFood + numberOfTransport + numberOfUtilities + numberOfOthers +
                                                                                 numberOfTransport;
    var remining_ = BudgetRules.FormatCurrency(currentBudget);

    // Because you didnt identify this field I suppose it $100.00
    var statusBudget_ = BudgetRules.BudgetStatus(currentBudget, monthlyLimit);
    var maxExpense_ = BudgetRules.FormatCurrency(maxExpense);
    var totalExpence_ = BudgetRules.FormatCurrency((totalExpence ?? 0));
    var totalExpenseOfFood_ = BudgetRules.FormatCurrency(totalExpenseOfFood ?? 0);
    var totalExpenseOfTransport_ = BudgetRules.FormatCurrency(totalExpenseOfTransport ?? 0);
    var totalExpenseOfEntertainment_ = BudgetRules.FormatCurrency(totalExpenseOfEntertainment ?? 0);
    var totalExpenseOfUtilities_ = BudgetRules.FormatCurrency(totalExpenseOfUtilities ?? 0);
    var totalExpenseOfOthers_ = BudgetRules.FormatCurrency(totalExpenseOfOthers ?? 0);

    //Making report 

    Console.WriteLine(); ;
    Console.WriteLine();
    Console.WriteLine("-----------------------------------------------------");
    Console.WriteLine($"{"Number of expenses: ",-25}{numberOfExpenses,15}");
    Console.WriteLine($"{"Total of expense: ",-25}{totalExpence_,15}    ");
    Console.WriteLine(msgAve);
    Console.WriteLine($"{"Highest of expense: ",-25}{maxExpense_,15}    ");
    Console.WriteLine(); ;

    Console.WriteLine($"{"Expense per category:",-25}");
    Console.WriteLine($"{"Food: ",-25}{totalExpenseOfFood_,15}");
    Console.WriteLine($"{"Transport: ",-25}{totalExpenseOfTransport_,15}");
    Console.WriteLine($"{"Entertainment: ",-25}{totalExpenseOfEntertainment_,15}");
    Console.WriteLine($"{"Utilities: ",-25}{totalExpenseOfUtilities_,15}");
    Console.WriteLine($"{"Others: ",-25}{totalExpenseOfOthers_,15}");
    Console.WriteLine("---------");
    Console.WriteLine($"Budget: {remining_} remaining of {monthlyBudget}");
    Console.WriteLine($"Budget status: {statusBudget_}");

}



//------------------------------------
//    3. Setting the mountly budget method
//------------------------------------

void SetMountlyBudget()
{
    //Variables difinitions

    Console.WriteLine();
    Console.WriteLine("> 3");
    Console.WriteLine($"Enter the montly budget (Positive number)");
    Console.WriteLine();

    //Getting monthly budget
    Console.Write("Montly Budget: ");
    while (true)
    {
        try
        {
            bool result = decimal.TryParse(Console.ReadLine(), out decimal Budget);
            if (!result)
            {
                throw new FormatException("Please enter a valid number");
            }

            Budget = BudgetRules.ValidateAmount(Budget);
            currentBudget += Budget;
            monthlyBudget = currentBudget;
            break;

        }
        catch (InvalidExpenseException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
            Console.Write($"Budget: ");
            continue;
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine();
            Console.Write($"Budget: ");
            continue;
        }

    }


    string currentStatus_;
    try
    {

        currentStatus_ = BudgetRules.BudgetStatus(currentBudget, monthlyLimit);
    }
    catch (InvalidExpenseException ex)
    {
        Console.WriteLine(ex.Message);
        return;
    }


    Console.WriteLine();
    Console.WriteLine("------------------------------");

    Console.WriteLine($"      Monthly budget: {BudgetRules.FormatCurrency(monthlyBudget)}");
    Console.WriteLine($"       Budget status: {currentStatus_}");
    return;
}



//---------------------------------
//    4. Exiting the program method
//---------------------------------
//
void Exit()
{
    //Code to exit the program
    Console.WriteLine();
    Console.WriteLine("                                -----------------------------------------------------");
    Console.WriteLine("                                |            Exit the Budget Expense Tracker         |");
    Console.WriteLine("                                |                                                    |");
    Console.WriteLine("                                -----------------------------------------------------");
    Console.WriteLine();
    Console.WriteLine();

    Environment.Exit(0);

}




