using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400045
{
    class MesinKopi
    {
        public string state;

        public MesinKopi()
        {
            state = "OFF";
        }

        public void PowerOn()
        {
            if (state == "OFF")
            {
                Console.WriteLine("Mesin Standby");
                state = "STANDBY";
            }

        }

        public void StartBrew()
        {
            if (state == "STANDBY")
            {
                Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                state = "BREWING";
            }
        }

        public void FinishBrew()
        {
            if (state == "BREWING")
            {
                Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                state = "STANDBY";
            }
        }

        public void StartMaintenance() { 
            if (state == "STANDBY")
            {
                Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                state = "MAINTENANCE";
            }
        }

        public void FinishMaintenance() { 
            if (state == "MAINTENANCE")
            {
                Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                state = "STANDBY";
            }
        }

        public void PowerOff() { 
            if (state == "STANDBY")
            {
                Console.WriteLine("Mesin Standby berubah menjadi OFF");
                state = "OFF";
            }
        }

    }
}
