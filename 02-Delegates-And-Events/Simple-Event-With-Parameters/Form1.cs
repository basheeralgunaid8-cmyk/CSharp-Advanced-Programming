using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Simple_Event_With_Parameters.UserControl1;

namespace Simple_Event_With_Parameters
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        
        }

        private void userControl11_CalculationCompleted(object sender, CalculationCompleted e)
        {

            int Result = e.Result;
             string ResultString = e.ResultString;
            MessageBox.Show("Calculation Completed. Result: " + Result.ToString(), "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

     
    }
}
