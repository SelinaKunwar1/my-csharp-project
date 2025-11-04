namespace Practise;

class Program
{
    static void Main(string[] args)
    {
         
        string userName = "Selina";
        int number = 0;
        //double pi  = 3.14159;
        bool isPrime = true;
        byte age = 21;
        char gender = 'M';
        
        string str = number.ToString();
        string pi = "3.14";
        
        
        double pie  = Convert.ToDouble(pi);
        
        Console.WriteLine(pie);
        //Console.WriteLine(pi);
        Console.WriteLine(gender);
        Console.WriteLine(age);
        Console.WriteLine(isPrime);
        Console.WriteLine(number);
        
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
       
    }

    //static void Constant()
    //{
      //  const double pi = 3.14;
   // }
   
}
