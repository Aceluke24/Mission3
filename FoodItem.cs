namespace Mission3;


//Stores the information for an individual food item.

// Use the constructor of the FoodItem to set the information for that food item when it is added.
//     HINT: You can use a List of FoodItem type to easily add and remove food items objects as
//     needed.
//     Make sure to include basic error handling (i.e. make sure the user selects a valid choice, no
// negative quantities, etc.)

public class FoodItem
{
    
    public string Name { get;  set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public DateTime ExpirationDate { get; set; }

    public FoodItem(String name, string category, int quantity, DateTime expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
    
    public FoodItem()
    {
        // This is an empty constructor
    }
    
    
    //Method that adds a food item to the inventory list passed in
    public void AddFoodItems(List<FoodItem> inventory)
    {
        Console.WriteLine("Enter the name of the food item");
        string name = Console.ReadLine();
        
        Console.WriteLine("Enter the category of the food item");
        string category = Console.ReadLine();

        //Error handling for quantity
        int quantity;
        do
        {
            Console.WriteLine("Enter the quantity of the food item");
        } while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0);

        
        //Error handling for expiration date
        DateTime expirationDate;
        do
        {
            Console.WriteLine("Enter the expiration date of the food item");
        } while (!DateTime.TryParse(Console.ReadLine(), out expirationDate));
        
        
        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        inventory.Add(newItem);
        
        Console.WriteLine($"{name} added successfully");
    }
    
    
    //Method that removes food items from the inventory list passed in
    public void DeleteFoodItems(List<FoodItem> inventory)
    {
        //If Inventory is empty returns string and ends method
        if (inventory.Count == 0)
        { 
            Console.WriteLine("Inventory is empty");
            return;
        }

        //Loops through the items in the list and prints them out
        foreach (FoodItem inventoryItem in inventory)
        {
            Console.WriteLine($"{inventoryItem.Name} {inventoryItem.Category} {inventoryItem.Quantity} {inventoryItem.ExpirationDate}");
        }
        
        //User enters the name of the item to delete, and it is removed
        Console.WriteLine("Enter the name of the food item to delete: ");
        string name = Console.ReadLine();
        
        FoodItem itemToRemove = inventory.FirstOrDefault(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        //Checks if the item is found or not
        if (itemToRemove == null)
        {
            Console.WriteLine($"{itemToRemove} could not be found");
        }
        else
        {
            inventory.Remove(itemToRemove);
            Console.WriteLine($"{itemToRemove.Name} deleted successfully");
        }
    }

    
    public void PrintFoodItems(List<FoodItem> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Inventory is empty");
            return;
        }
        
        Console.WriteLine("\nCurrent Inventory:");
        foreach (FoodItem item in inventory)
        {
            Console.WriteLine($"{item.Name} {item.Category} {item.Quantity} {item.ExpirationDate.ToShortDateString()}");
        }
    }
}


