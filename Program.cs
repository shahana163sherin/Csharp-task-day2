namespace ConsoleApp5_task_day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());
            if(num <= 1)
            {
                Console.WriteLine("The number is not prime");

                return;
            }
            else
            {
                bool isPrime = true;
                for(int i =2; i< Math.Sqrt(num); i++)
                {
                    if(num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }

                }
                if (isPrime == true)
                {
                    Console.WriteLine("The number is prime");

                }
                else {
                    Console.WriteLine("The number is not prime");

                }

            }
        }
    }
}
