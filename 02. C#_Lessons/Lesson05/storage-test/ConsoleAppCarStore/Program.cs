namespace ConsoleAppCarStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int len;

        l1:  
            Console.Write("say: ");

            if (!int.TryParse(Console.ReadLine(), out len) || len <= 0)
            {
                goto l1;
            }

            Car[] cars = new Car[len];

            for (int i = 0; i < cars.Length; i++)
            {
                Car car = new Car();

                Console.Write($"{i + 1}. marka: ");
                car.marka = Console.ReadLine();

                Console.Write($"{i + 1}. model: ");
                car.model = Console.ReadLine();

                cars[i] = car;
            }

            Console.WriteLine("==============================================");

            for (int i = 0; i < cars.Length; i++)
            {
                Console.Write($"{i + 1}. ");
                Console.WriteLine(cars[i]);
            }
        }
    }
}
