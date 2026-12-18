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

                car.marka = Helper.ReadMarka();

                Console.Write($"{i + 1}. model: ");
                car.model = Console.ReadLine();

                int year;
            l2:
                Console.Write($"{i + 1}. year: ");
                string yearStr = Console.ReadLine();
                if (!int.TryParse(yearStr, out year) || year < 1980)
                {
                    Console.WriteLine($"{yearStr} uygun il deyil!");
                    goto l2;
                }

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
