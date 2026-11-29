using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simple_Event_With_Parameters
{
    public partial class UserControl1 : UserControl
    {
        //EventArgs is a container for information about an event.
        //    You create your own class derived from it and put the data you want to send inside.
        public class CalculationCompleted : EventArgs
        {

            public int Result { get; set; }
            public string ResultString { get; set; }

        }

     public event EventHandler<CalculationCompleted> CalculationSelected;
        
        private int _result;

        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnCalculation_Click(object sender, EventArgs e)
        {
            int number1 = Convert.ToInt32(txtNumber1.Text);
            int number2 = Convert.ToInt32(txtNumber2.Text);
            _result = number1 + number2;
            var args = new CalculationCompleted
            {
                Result = _result,
                ResultString = _result.ToString()
            };
            lblResult.Text= _result.ToString();
            // Raise the CalculationCompleted event and pass the result as an argument
            CalculationSelected?.Invoke(this, args);

        }
    }
}
