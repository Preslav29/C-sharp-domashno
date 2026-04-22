namespace Domashno_2026_Preslav_Kolev

    /* Да се създаде C# клас Хотелска резервация , със следните полета имена на госта, дата на пристигане, тип на стаята, дата на заминаване. Класът да съдържа конструктори и свойства за инициализацията на полетата. 
Да се създаде метод който извежда информацията за резервацията като низ.

Упътване: Информацията за полетата се чете от клавиатурата.*/

{
    class HotelReservation
    { private string guestName;
    private string arrivalDate;
private string roomType;
private string departureDate;
        public HotelReservation(string guestName, string arrivalDate, string roomType, string departureDate)
        { this.guestName = guestName;
            this.arrivalDate = arrivalDate;
            this.roomType = roomType;
            this.departureDate = departureDate;
        }
        public string GuestName
        {
            get { return guestName; }
            set { guestName = value; } 
            }
        public string ArrivalDate
        {
            get { return arrivalDate; }
            set { arrivalDate = value; }
        }
        public string RoomType
        {
            get { return roomType; }
            set { roomType = value; }
        }
       
        public string DepartureDate
        {
            get { return departureDate; }
            set { departureDate = value; }

        }

        
        public string PrintInfo()
        {
            return $"Ime Gost: {guestName}, Data na Pristigane: {arrivalDate}, Tip na Staya: {roomType}, Den na Zaminavane: {departureDate}";
        } 
        
    }
    internal class Program
    {
        static void Main(string[] args)
        
       
        {
            Console.WriteLine("Ime Gost:");
            string n = Console.ReadLine();
            Console.WriteLine("Data na nastanyavane:");
            string a = Console.ReadLine();
            Console.WriteLine("Tip na staya:");
            string t = Console.ReadLine();
            Console.WriteLine("Data na zaminavane:");
            string d = Console.ReadLine();
        
        HotelReservation reservation1 = new HotelReservation(n, a, t, d);
            Console.WriteLine(reservation1.PrintInfo());
            
        }
    }
}
