namespace Delegates_Exercise_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // sensor => adjust the temp (input temp)
            // Display
            // Alarm

            Sensor sensor = new Sensor();
            Display display = new Display();
            Alarm alarm = new Alarm(20);

            // subscribtion
            sensor.sensorChanged += display.ShowTemprature;
            sensor.sensorChanged += alarm.FireAlarm;

            while (true)
            {
                Console.WriteLine("Welcome to the tempreature system");
                Console.WriteLine("1. Set the tempreature");
                Console.WriteLine("2. Set the alarm value (defult 20)");
                Console.WriteLine("3. Exit");

                var result = Console.ReadLine();

                switch (result)
                {
                    case "1":
                        Console.WriteLine("Enter the tempreature value");
                        var tempValue = Convert.ToInt32(Console.ReadLine());
                        sensor.changeTemprature(tempValue);
                        break;
                    case "2":
                        Console.WriteLine("Enter the alarm value");
                        var alarmValue = Convert.ToInt32(Console.ReadLine());
                        alarm.SetAlarmValue(alarmValue);
                        break;
                    case "3":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }

            
        }
    }
}
