namespace Practise;

class Program
{
    static void Main(string[] args)
    {
         
        string userName = "Selina";
        int number = 5;
        //double pi  = 3.14159;
       
        
        Console.WriteLine("Error Explanation: You cannot modify a constant because its value is fixed at compile time.");

        Circle circle = new Circle(5);
        Console.WriteLine($"Radius: {circle.Radius}");
        Console.WriteLine($"Area: {circle.CalculateArea()}");
        Console.WriteLine($"Perimeter: {circle.CalculatePerimeter()}");
        
        bool isPrime = true;
        byte age = 21;
        char gender = 'M';
        long myLong = 1234567890L;
        float myFloat = 3.14f;
        decimal myDecimal = 19.99m;
        short myShort = 2000;
        double myDouble = 3.14159;
        
        // Type conversions
        string str = number.ToString();
        string pi = "3.14";
        double pie  = Convert.ToDouble(pi);
        
        Console.WriteLine(pie);
        //Console.WriteLine(pi);
        Console.WriteLine(gender);
        Console.WriteLine(age);
        Console.WriteLine(isPrime);
        Console.WriteLine(number);
        Console.WriteLine(myLong);
        Console.WriteLine(myFloat);
        Console.WriteLine(myDecimal);
        Console.WriteLine(myShort);
        Console.WriteLine(myDouble);
        Console.WriteLine($"Converted int (5) to string: {number}");
        Console.WriteLine($"Converted string (\"3.14\") to double: {pie}");
        
       //  Console.WriteLine(userName);
       //  Console.WriteLine(luckyNumber);
       
      
       Console.WriteLine($"Hello, {userName}! Your number is {number}");
       int[] myNum ={11, 2, 3, 41, 5 };
       Console.WriteLine("My original array");
       foreach (int num in myNum)
       {
           Console.WriteLine(num);
       }
       Array.Sort(myNum);
       Console.WriteLine("Sorted array");
       foreach (int num in myNum)
       {
           Console.WriteLine(num);
       }
       Array.Reverse(myNum);
       Console.WriteLine("Reverse array");
       foreach (var item in myNum)
       {
           Console.WriteLine(item);
       }

       int index = Array.IndexOf(myNum, 5);
       Console.WriteLine($"Index of 5 is:{index}");
       
       // Create DateTime for your birthdate
       DateTime birthDate = new DateTime(2004, 5, 15); // Change to your actual birthdate
       DateTime currentDate = DateTime.Now;

       // Calculate age
       TimeSpan ageSpan = currentDate - birthDate;
       int ageInYears = (int)(ageSpan.Days / 365.25);

       // Add 10 days to birthdate
       DateTime newDate = birthDate.AddDays(10);

       // Display results
       Console.WriteLine($"Your Birthdate: {birthDate.ToShortDateString()}");
       Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
       Console.WriteLine($"Your Age: {ageInYears} years");
       Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
       
       
       // Create a List of favorite fruits
       List<string> fruits = new List<string> { "Mango", "Apple", "Banana" };

       // Add and remove fruits
       fruits.Add("Strawberry");
       fruits.Remove("Apple");

       Console.WriteLine("My Favorite Fruits:");
       foreach (string fruit in fruits)
       {
           Console.WriteLine($"- {fruit}");
       }

       // Create a Dictionary with fruit IDs
       Dictionary<int, string> fruitDict = new Dictionary<int, string>
       {
           { 1, "Mango" },
           { 2, "Banana" },
           { 3, "Strawberry" }
       };

       // Add a new fruit entry
       fruitDict.Add(4, "Grapes");

       Console.WriteLine("\nFruit Dictionary (ID → Name):");
       foreach (var pair in fruitDict)
       {
           Console.WriteLine($"{pair.Key} → {pair.Value}");
       }
    
    }
    
    //static void Constant()
    //{
      //  const double pi = 3.14;
   // }
   
   
}
