using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace weak11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Btnresult_Click(object sender, EventArgs e)
        {
            try
            {   //reading three marks
                double program, database, networking;
                program = double.Parse(textprogram.Text);
                database = double.Parse(textdata.Text);
                networking = double.Parse(textnet.Text);
                //Reading Student name
                String fullname;
                fullname = textname.Text.Trim();
                if (fullname == "")
                {
                    MessageBox.Show("Fadlan soo gali magaca o dhamestiran");
                    return;
                }//checking is number
                if (fullname.Any(char.IsDigit))
                {
                    MessageBox.Show("Fullname  isnot allowed Numbers");
                    return;
                }//checking is uper firts later
                if (!char.IsUpper(fullname[0]))
                {
                    MessageBox.Show("Firts Letter must be upper");
                    return;
                }
                if (fullname.Length < 12)
                {
                    MessageBox.Show("Name Must less then 12 ");
                    return;
                }
                if (validatemarks(program, database, networking)){
                    MessageBox.Show("Waxa la ogol yahy kaliya double");
                    return;
                }
                double summarks=sum(program,database, networking);
                tlabel.Text = summarks.ToString();
                tlabel.Text = summarks.ToString();
                //calling the function avvrage
                double avrra;
                avrra = avvrage(summarks);
                Alabel.Text = avrra.ToString("f2");
                //
                String grad;
                grad = grades(avrra);
                glabel.Text = grad.ToString();
            }
            //caliing sum function
                
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa la ogal yahy double kaliya");

            }
        }
        public bool validatemarks(double p, double d, double n)
        {
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                MessageBox.Show("Waxa la ogol yahy kaliya double");
                return false;
            }
            return true;
        }
        public double sum(double p, double d,double n)
        {
            //creating local variale used marks
            double sum =p+d+n;
            return sum;
        }
        //creating avvrage marks
        public double avvrage(double total)
        {
            double avvrage;
            avvrage = total / 3;
            return avvrage;
        }
        //creating function 
        public String grades(double grade)
        {
            if (grade >= 90)
            {
                return "A";
            }
            if (grade >= 80)
            {
                return "B";
            }
            if (grade >= 70)
            {
                return "C";
            }
            else
            {
                return "fall";
            }
        }
    }

}
