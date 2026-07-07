using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Ticket_Simulator
{
    public class TheParkedCarClass
    {
        //this problem tells us that this class is responsible for the cars make, model, color, license number, and the number of minutes its been parked
        //with that being said, we need five feilds to hold this data
        //everything will need to be a string except how long its been parked
        //though the name can be misleading, license numbers do contain characters 
        public string make;
        public string model;
        public string color;
        public string licenseNumber;
        public int totalMinutesParked;

        //we have to make sure here that this constructer can take in all these values and put together a well described car for us
        public TheParkedCarClass(string carMake, string carModel, string carColor, string carLicenseNumber, int carMinutes)
        {
            //right here it will take the values that we pass it, and change our fields to match what we tell it
            make = carMake;
            model = carModel;
            color = carColor;
            licenseNumber = carLicenseNumber;
            totalMinutesParked = carMinutes;
        }
    }
}
