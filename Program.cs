//Luke Heaton
//Mission 3 Class Assignment
//A simple Food Bank Inventory System that allows A local food bank to track
//food items, monitor expiration dates, and manage donations and distributions.



//A food item consists of:
// • Name (e.g., "Canned Beans")
// • Category (e.g., "Canned Goods", "Dairy", "Produce")
// • Quantity (e.g., 15 units)
// • Expiration Date

// Your system should provide a menu to allow the user to:
//     • Add Food Items
//     • Delete Food Items
//     • Print List of Current Food Items
//     • Exit the Program

// There should be at least two classes in the program (you can add more if you would like):
// Program.cs: Main class that controls the flow of the program and allows the user to choose
// what they would like to do and executes those tasks.
//     • FoodItem: Stores the information for an individual food item.


// Use the constructor of the FoodItem to set the information for that food item when it is added.
//     HINT: You can use a List of FoodItem type to easily add and remove food items objects as
//     needed.
//     Make sure to include basic error handling (i.e. make sure the user selects a valid choice, no
// negative quantities, etc.)


using Mission3;

FoodItem ft = new FoodItem();


int option = 0;

List<FoodItem> inventory = new List<FoodItem>();


while (option != 4)
{
    Console.Write("""
                  Please select an option:
                  1: Add Food Items
                  2: Delete Food Items
                  3: Print List of Current Food Items
                  4: Exit the Program
                  > 
                  """);

    if (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 4)
    {
        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.\n");
        continue; // go back to menu
    }

    if (option == 1)
    { 
        ft.AddFoodItems(inventory);
    }
    else if (option == 2)
    {
       ft.DeleteFoodItems(inventory);
    }
    else if (option == 3)
    {
        ft.PrintFoodItems(inventory);
    }
    else if (option == 4)
    {
        Console.WriteLine("Exiting program...");
    }

    Console.WriteLine(); // spacing before showing menu again
}
