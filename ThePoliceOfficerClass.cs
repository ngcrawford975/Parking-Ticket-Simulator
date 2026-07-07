using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Parking_Ticket_Simulator
{
    public class ThePoliceOfficerClass
    {
        //this class really only needs to hold the officers name and badge number
        //I'm going to establish these here
        public string officerName;
        public string officerBadgeNumber;

        //same as teh rest, make sure it can accept what we pass it
        public ThePoliceOfficerClass(string issuingName, string issuingBadge)
        {
            officerName = issuingName;
            officerBadgeNumber = issuingBadge;
        }

        //here we can make sure that the officer takes everything into account when issuing a ticket
        //here we'll declare the method
        public TheParkingTicketClass ticketDescision(TheParkedCarClass car1, TheParkingMeterClass meter1)
        {
            //this is a quick validation to check if the cars total minutes parked is greater than the amount of paid minutes
            if (car1.totalMinutesParked > meter1.paidMinutesofParking)
            {
                return new TheParkingTicketClass(
                    car1,
                    this,
                    meter1.paidMinutesofParking,
                    car1.totalMinutesParked
                );
            }

            //i'm throwing this in here just in case a ticket wasn't issued
            return null;
        }
    }
}
