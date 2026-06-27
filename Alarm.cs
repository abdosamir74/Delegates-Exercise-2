using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Exercise_2
{
    internal class Alarm
    {
        public int alarmValue { get; set; } // Threshold

        public Alarm(int alarmTemp) 
        { 
            alarmValue = alarmTemp;
        }
        public void SetAlarmValue(int newAlarmValue)
        {
            alarmValue = newAlarmValue;
        }
        public void FireAlarm(object? objecct, TempArgs tempArgs)
        {
            if (tempArgs.Temprature > alarmValue)
            {
                Console.WriteLine($"Take care! The temp value {tempArgs.Temprature} is grater than {alarmValue}");
            }
            
        }
    }
}
