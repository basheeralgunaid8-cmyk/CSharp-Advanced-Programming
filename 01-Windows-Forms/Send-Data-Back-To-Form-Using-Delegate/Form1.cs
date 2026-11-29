using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Send_Data_Back_To_Form_Using_Delegate
{
    public partial class Form1 : Form
    {
        private readonly int personID;

        public Form1()
        {
            InitializeComponent();
         
        }

        private void Form1_Click(object sender, EventArgs e)
        {

           
        }
        private void From2_CallBack(int ID)
        {
            lblPersonID.Text = ID.ToString();
        }

        private void btnOpenForm2_Click(object sender, EventArgs e)
        {
            //using (var from2 = new Form2())
            //{
            //    from2.callback += From2_CallBack;
            //    from2.ShowDialog();
            //}

        }
    }
}
