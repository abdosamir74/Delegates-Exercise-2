using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Exercise_2
{
    internal class Sensor
    {
        // Declare event
        public event EventHandler<TempArgs> sensorChanged;
        private int currentTemprature { get; set; }

        public void changeTemprature(int newTemprature)
        {
            currentTemprature = newTemprature;

            sensorChanged.Invoke(this, new TempArgs(newTemprature));
        }
    }
}
