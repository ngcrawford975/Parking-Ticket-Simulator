using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parking_Ticket_Simulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //right here we will let the user input whatever they like
            // this will link our textboxes to our objects that we created
            TheParkedCarClass car1 = new TheParkedCarClass(
                //this will take into account everything that the 'officer' typed into the boxes to describe the car and the total minutes it was parked
                makeBox.Text,
                modelBox.Text,
                colorBox.Text,
                licenseBox.Text,
                int.Parse(minutesParkedBox.Text)
                );

            //here, we will use the parking meter class and do about the same thing, but with the total amount of minutes purchased
            //just like before, this will take in the officers input and use it as our variable
            TheParkingMeterClass meter1 = new TheParkingMeterClass(
                int.Parse(minutesPurchasedBox.Text)
                );

            //here, we can do the exact same thing for when the 'officer' enters his or her badge number and name
            ThePoliceOfficerClass officer1 = new ThePoliceOfficerClass(
                officerNameBox.Text,
                officerBadgeBox.Text
                );

            //here, the officer can check for valication using our function from our police officer class
            TheParkingTicketClass ticket = officer1.ticketDescision(car1, meter1);

            //here, we can throw in an if statement for if a ticket was decided to be issues
            if (ticket != null)
            {
                ParkingTicket ticketForm = new ParkingTicket(ticket);
                ticketForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("A ticked was not issued");
            }
        }
    }
}

