using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Ticket_Simulator
{
    public class TheParkingTicketClass
    {
        //this is a hefty class
        //it is responsible for the cars description so it can report it, to report the amout of the fine, and to report the name and badge number of the officer
        //first, we have to make sure the ticket knows what car were talking about
        //this will use the fields of theparkedcar class to describe car1
        public TheParkedCarClass car1;
        //next, we need to make sure we identify the officer that issued the ticket
        public ThePoliceOfficerClass issuingOfficer;
        //since we don't need the whole object and all it's fields for the amount fined,
        public double amountFined;
        //the parking ticket also needs to know how many minutes were paid so it can disply them
        public int paidMinutesofParking;
        //it also needs to know the total number of minutes the car was actually parked
        public int totalMinutesParked;

        //now we make sure that the parking ticket can take in  all the values we want it to
        public TheParkingTicketClass(TheParkedCarClass car1, ThePoliceOfficerClass issuingOfficer, int paidMinutesofParking, int totalMinutesParked)
        {
            //now we have to make sure it updates our fields like in our other classes
            // im adding 'this.' here to make sure it usese the field inside this class, and not one with the same name
            this.car1 = car1;
            this.issuingOfficer = issuingOfficer;
            this.paidMinutesofParking = paidMinutesofParking;
            this.totalMinutesParked = totalMinutesParked;

            //right here we have to make sure it calls our fineMath() to actually calculate the fine
            amountFined = fineMath();
        }

        //this is where we will perform the math behind the amoung thats being fined
        //the instructions made it seem like this was the class that would include this math
        private double fineMath()
        {
            int minutesOverParked = totalMinutesParked - paidMinutesofParking;

            double fineAmount = 25.0;

            if (minutesOverParked > 60)
            {
                // im rounding up to the nearest hour here
                // im also subtracting 60 because the first hour is always twenty five dollars
                int hoursOver = (int)Math.Ceiling((minutesOverParked - 60) / 60.0);
                fineAmount += hoursOver * 10.0;
            }

            return fineAmount;
        }

    }
}
