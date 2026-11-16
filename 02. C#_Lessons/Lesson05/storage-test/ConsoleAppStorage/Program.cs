namespace ConsoleAppStorage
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

            Language[] langs = new Language[len];

            langs[0] = new Language();
            langs[0].name = "C#";
            langs[0].description = "C# is a modern, object-oriented programming language developed by Microsoft.";

            Language langJs = new Language();
            langJs.name = "JavaScript";
            langJs.description = "JavaScript is a versatile, high-level programming language primarily used for web development.";

            langs[1] = langJs;

            langs[2] = new Language()
            {
                name = "Dart",
                description = "Dart is a programming language optimized for building mobile, desktop, server, and web applications."
            };

            for (int i = 0; i < langs.Length; i++)
            {
                Console.Write($"{i + 1} . ");
                Console.WriteLine(langs[i]);
            }

            //Language langCsharp = new Language();
            //langCsharp.name = "C#";
            //langCsharp.description = "C# is a modern, object-oriented programming language developed by Microsoft.";

            //Language langJs = new Language();
            //langJs.name = "JavaScript";
            //langJs.description = "JavaScript is a versatile, high-level programming language primarily used for web development.";

            //Console.WriteLine(langCsharp);
            //Console.WriteLine(langJs);
        }
    }
}
