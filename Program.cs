namespace Workshop_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // BankAccount
            BankAccount acc = new BankAccount("5000", 1000);
            Console.WriteLine($"Account Number: {acc.AccountNumber}");
            acc.Deposit(500);
            acc.Withdraw(200);
            Console.WriteLine($"Remaining Balance: {acc.Balance}\n");

            // Vehicle inheritance
            Car car = new Car { Brand = "BMW", Speed = 120, Seats = 5 };
            Motorcycle bike = new Motorcycle { Brand = "Yamaha", Speed = 90, Type = "Sport" };


            car.Start();
            car.DisplayInfo();
            car.Stop();


            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
            Console.WriteLine();

            // Printer overloading
            Printer printer = new Printer();
            printer.Print("Hello World");
            printer.Print(321);
            printer.Print("Repeated Message", 3);
            Console.WriteLine();

            // Teacher inheritance
            NepaliTeacher nt = new NepaliTeacher();
            nt.Name = "Darsan";
            nt.Teaching();
            nt.SalaryInfo();


            EnglishTeacher et = new EnglishTeacher();
            et.Name = "Anuj";
            et.Teaching();
            et.SalaryInfo();
            Console.WriteLine();

            // Abstract Vehicle
            AbstractVehicle abstractCar = new AbstractCar();
            AbstractVehicle abstractBike = new Bike();


            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();


            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
            Console.WriteLine();

            // Electronic Store
            ElectronicsStore store = new ElectronicsStore();
            Laptop l1 = new Laptop("Dell", 80000);
            Smartphone s1 = new Smartphone("Samsung", 60000);


            store.AddDevice(l1);
            store.AddDevice(s1);


            store.ShowAllDeviceDetails();
    }
    }
}
