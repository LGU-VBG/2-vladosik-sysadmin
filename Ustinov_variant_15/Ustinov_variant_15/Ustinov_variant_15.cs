using System;

namespace GeneratorElectricianSimulation
{
    // Diesel generator
    public class Generator
    {
        // constantes
        private const double MaxFuel = 80;
        private const double FuelThreshold = 15;

        // generator health
        public double Fuel { get; private set; }
        public int HoursUntilService { get; private set; } // next TO

        // generator random fuel consumption
        private readonly Random _random = new Random();
        // lamdra for random fuel consumption (3–6 литров)
        private readonly Func<int> _getHourlyConsumption = () => new Random().Next(3, 7);

        // events
        public event EventHandler FuelLow;
        public event EventHandler ServiceRequired;

        public Generator()
        {
            Fuel = 60;               // start fuel quantity
            HoursUntilService = 15;  // 15 hours for first TO
        }

        // full tank of fuel
        public void Refuel()
        {
            Fuel = MaxFuel;
            Console.WriteLine("Электрик заправил генератор до полного бака (80 л).");
        }

        // TO, reset counter for next
        public void PerformService()
        {
            HoursUntilService = 50;
            Console.WriteLine("Электрик провёл плановое ТО. Следующее ТО через 50 часов.");
        }

        // one hour work simulation.
        // true – generator continues work, false – empty fuel tank, stop.
        public bool SimulateHour(int hourNumber)
        {
            // display the current state before the events

            Console.WriteLine($"\n[Час {hourNumber}] Топливо: {Fuel:F2} л | До ТО: {HoursUntilService} ч");

            // Checking the need for TO
            if (HoursUntilService == 0)
                OnServiceRequired();

            // Checking low fuel level
            if (Fuel < FuelThreshold)
                OnFuelLow();

            // If after all events there is no fuel, stop
            if (Fuel <= 0)
            {
                Console.WriteLine($"Час {hourNumber}: Генератор остановлен из-за отсутствия топлива.");
                return false;
            }

            // Fuel consumption per hour (lambda expression)
            int consumption = _getHourlyConsumption();
            Fuel -= consumption;
            Console.WriteLine($"Расход: {consumption} л, остаток: {Fuel:F2} л");

            // We are reducing the counter of hours until the next TO
            if (HoursUntilService > 0)
                HoursUntilService--;

            // Checking if the fuel has run out after consumption
            if (Fuel <= 0)
            {
                Console.WriteLine($"Час {hourNumber}: Генератор остановлен из-за нехватки топлива.");
                return false;
            }

            return true;
        }

        // Protected methods for raising events
        protected virtual void OnFuelLow() => FuelLow?.Invoke(this, EventArgs.Empty);
        protected virtual void OnServiceRequired() => ServiceRequired?.Invoke(this, EventArgs.Empty);
    }

    // Electrician responding to generator events
    // Subscription to events is done via lambda expressions
    public class Electrician
    {
        public Electrician(Generator generator)
        {
            // Using lambda expressions instead of separate methods
            generator.FuelLow += (sender, e) =>
            {
                Console.WriteLine("СОБЫТИЕ: Требуется топливо!");
                generator.Refuel();
            };

            generator.ServiceRequired += (sender, e) =>
            {
                Console.WriteLine("СОБЫТИЕ: Плановое техническое обслуживание!");
                generator.PerformService();
            };
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Симуляция работы генератора и электрика\n");

            Generator generator = new Generator();
            Electrician electrician = new Electrician(generator); // subscription to events

            const int maxHours = 100; // limit the simulation to 100 hours for clarity
            int hour = 1;

            while (hour <= maxHours)
            {
                bool isRunning = generator.SimulateHour(hour);
                if (!isRunning)
                    break;
                hour++;
            
                System.Threading.Thread.Sleep(300);
            }

            Console.WriteLine("\nСимуляция завершена ");
        }
    }
}