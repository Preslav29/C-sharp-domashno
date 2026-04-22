namespace zadacha_3
{
    class Worker
    {
        private int socialNum;
        private string name;
        private int yearsExp;
        private string position;

        // Конструктор 1
        public Worker(string name)
        {
            this.name = name;
            this.socialNum = 0;
            this.yearsExp = 0;
            Console.WriteLine("Tekushta dlajnost:");
            this.position = Console.ReadLine();
        }

        // Конструктор 2
        public Worker(int socialNum, string name, int yearsExp, string position)
        {
            this.socialNum = socialNum;
            this.name = name;
            this.yearsExp = yearsExp;
            this.position = position;
        }

        public int SocialNum { 
            get { return socialNum; } 
            set { socialNum = value; } 
        }
        public string Name { 
            get { return name; } 
            set { name = value; } 
        }
        public int YearsExp { 
            get { return yearsExp; } 
            set { yearsExp = value; } 
        }
        public string Position { 
            get { return position; } 
            set { position = value; 
            } 
        }

        public string PrintInfo()
        {
            return $"Soc: {socialNum}, Ime: {name}, Staj: {yearsExp}, Dlajnost: {position}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Worker w1 = new Worker("Ivan Ivanov");
            Console.WriteLine(w1.PrintInfo());

            Worker w2 = new Worker("Violeta Bagryana");
            Console.WriteLine(w2.PrintInfo());

            Worker w3 = new Worker(12345, "Samuil Petrov", 10, "director");
            Console.WriteLine(w3.PrintInfo());
        }
    }
}
