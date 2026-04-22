namespace zadacha_2
{
    class CopyMachine
    {
        private string connection;
        private string paperFormat;
        private int pagesPerMin;
        private bool isColor;
        private double price;

        public CopyMachine(string connection, string paperFormat, int pagesPerMin, bool isColor, double price)
        {
            this.connection = connection;
            this.paperFormat = paperFormat;
            this.pagesPerMin = pagesPerMin;
            this.isColor = isColor;
            this.price = price;
        }

        public string Connection {
            get { return connection; } 
            set { connection = value; } }
        public string PaperFormat {
            get { return paperFormat; } 
            set { paperFormat = value; } }
        public int PagesPerMin {
            get { return pagesPerMin; } 
            set { pagesPerMin = value; } }
        public bool IsColor {
            get { return isColor; } 
            set { isColor = value; } }
        public double Price {
            get { return price; } 
            set { price = value; } }
        public void VzemiInfo()
        {
            Console.WriteLine("Mrejova vrazka:");
            connection = Console.ReadLine();
            Console.WriteLine("Format hartiq:");
            paperFormat = Console.ReadLine();
            Console.WriteLine("Str./min:");
            pagesPerMin = int.Parse(Console.ReadLine());
            Console.WriteLine("Cvetno true/false:");
            isColor = bool.Parse(Console.ReadLine());
            Console.WriteLine("Cena:");
            price = double.Parse(Console.ReadLine());
        }
        public string PrintInfo()
        {
            string colorText = isColor ? "Cvetno" : "Cherno-byalo";
            return $"Vrazka: {connection}, Format: {paperFormat}, " +
                   $"Str./min: {pagesPerMin}, Pechat: {colorText}, Cena: {price} lv.";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            CopyMachine m1 = new CopyMachine("", "", 0, false, 0);
            m1.VzemiInfo();
            Console.WriteLine(m1.PrintInfo());
        }
    }
}
