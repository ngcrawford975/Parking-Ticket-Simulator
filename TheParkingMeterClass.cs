using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Ticket_Simulator
{
    public class TheParkingMeterClass
    {
        //the problem says that the only responsibility of this class is to know how long the driver paid to park (minutes)
        //this class isnt as long as some others, but works in the same way
        //first we'll tell it our feild and type
        public int paidMinutesofParking;

        //next, we'll make sure it can take in the value we pass it
        public TheParkingMeterClass(int minutesofParking)
        {
            //lastly, we make sure it updates the field it's responsible for
            paidMinutesofParking = minutesofParking;
        }
    }
}
