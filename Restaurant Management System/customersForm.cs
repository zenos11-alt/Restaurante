using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurant_Management_System
{
    public partial class customersForm : UserControl
    {
        public customersForm()
        {
            InitializeComponent();
            displayCustomers();
        }

        public void displayCustomers()
        {
            customersList cData = new customersList();
            List<customersList> listData = cData.customerListData();
            dataGridView1.DataSource = listData;
        }
    }
}
