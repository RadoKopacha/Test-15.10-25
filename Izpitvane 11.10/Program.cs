namespace Izpitvane_11._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
           int number = int.Parse(Console.ReadLine());
           IsEven clas = new IsEven();
           bool result = clas.TestIfEven(number);
           Console.WriteLine(result);
        }
    }
}
