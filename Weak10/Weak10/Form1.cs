using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Weak10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }
        public void sum(int x, int y)
        {
            int z = x + y;
            display.Text = z.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1, num2;
            try
            {
                num1 = int.Parse(tx1.Text);
                num2 = int.Parse(tx2.Text);
                //data integrity
                if (num1 > 0 && num2 > 0)
                {
                    //Calling method sum
                    sum(num1, num2);

                }
                else
                {
                    MessageBox.Show("Enter Vaid Amount");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //sum(100, 900);//Value Argument

            //sum(x:12, y:12);//Named Argument
        }
    }
}
