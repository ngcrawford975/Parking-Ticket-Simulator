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
    public partial class ParkingTicket : Form
    {
        // right here, we need to add a varible that will hold our parking ticket that the officer fills in
        private TheParkingTicketClass ticket;

        //this constructor here will take in the ticket object that we put together
        public ParkingTicket(TheParkingTicketClass ticket)
        {
            InitializeComponent();
            this.ticket = ticket;
            //here we can call the displayticketinfo method to make sure all of our information fills out the ticket athat the officer is issuing
            DisplayTicketInfo();
        }

        //this is the part that will display all the input using the classes and objects we established earlier
        private void DisplayTicketInfo()
        {
            //you can see where it uses the car1 object to display our info from our parked car class to describe the car
            makeTextbox.Text = ticket.car1.make;
            modelTextbox.Text = ticket.car1.model;
            colorTextbox.Text = ticket.car1.color;
            licenseTextbox.Text = ticket.car1.licenseNumber;

            
            officerNametextbox.Text = ticket.issuingOfficer.officerName;
            officerBadgetextbox.Text = ticket.issuingOfficer.officerBadgeNumber;

            
            minutesPurchasedtextbox.Text = ticket.paidMinutesofParking.ToString();
            minutesParkedtextbox.Text = ticket.totalMinutesParked.ToString();

            
            finetextbox.Text = ticket.amountFined.ToString("C2");
        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
