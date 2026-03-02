using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant_Reservation
{
    public partial class frmRestaurantReservation : Form
    {

        public string name, contact, paymentMode;
        public int partySize;

        public frmRestaurantReservation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isDataComplete() == true) {
                name = tbFullname.Text;
                contact = tbContact.Text;
                partySize = Convert.ToInt32(cbPartySize.SelectedItem);
                if (rbCash.Checked == true)
                {
                    paymentMode = "Cash Payment";
                }
                else {
                    paymentMode = "Credit Payment";
                }

                MessageBox.Show("Fullname: " + name + "\nContact: " + contact + "\nParty Size: " + 
                    partySize + "\nPayment Mode: " + paymentMode);
            }
        }

        private void frmRestaurantReservation_Load(object sender, EventArgs e)
        {
            cbPartySize.Items.Clear();
            for (int size = 1; size <= 15; size++) {
                cbPartySize.Items.Add(size);
            }
            tbFullname.Text = "";
            tbContact.Text = "";
            rbCash.Checked = false;
            rbCredit.Checked = false;
            cbPartySize.SelectedIndex = -1;
        }

        public bool isDataComplete()
        {
            if(tbFullname.Text == "")
            {
                MessageBox.Show("Full name is required");
                tbFullname.Focus();
                return false;
            }
            else if(tbContact.Text == "")
            {
                MessageBox.Show("Contact name is required");
                tbContact.Focus();
                return false;
            }
            else if(cbPartySize.Text == "")
            {
                MessageBox.Show("Party Size is required");
                cbPartySize.Focus();
                return false;
            }
            else if(rbCash.Checked = false && rbCredit.Checked == false)
            {
                MessageBox.Show("Payment Mode is Required");
                rbCash.Focus();
                return false;
            }
            else 
            {
                return true;
            }
        }

    }
  }
