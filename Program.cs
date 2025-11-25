using System.ComponentModel.Design;

internal class Program
{
    private static void Main(string[] args)
    {
        

        int bagels = 0;

        double bagelPriceHalfDozen = 0.75D;

        double bagelPriceFull = 0.60D;

        double totalCost = 0.0;

        Console.WriteLine("Hello, how many bagels do you need?!");
        bagels = Convert.ToInt32(Console.ReadLine());



        if (bagels <= 5)
        {
            Console.WriteLine(Convert.ToDouble(totalCost));
            totalCost = Convert.ToDouble(bagels * bagelPriceHalfDozen);





        }


        else 
             
          
        {
             totalCost = Convert.ToDouble(bagels * bagelPriceFull);
        }
        Console.WriteLine("the total cost is R " + totalCost);
    }
}