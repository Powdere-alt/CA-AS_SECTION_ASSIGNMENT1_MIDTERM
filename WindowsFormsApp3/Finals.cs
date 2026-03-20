using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Finals : Form
    {
        public Finals()
        {
            InitializeComponent();
        }

        private void Final_Lab1_TextChanged(object sender, EventArgs e)
        {

        }
        public class FinaltermData
        {
            public double Final_Ass1 { get; set; }
            public double Final_Ass2 { get; set; }
            public double Final_Seat1 { get; set; }
            public double Final_Seat2 { get; set; }
            public double Final_Rec1 { get; set; }
            public double Final_Rec2 { get; set; }
            public double Final_Lab1 { get; set; }
            public double Final_Lab2 { get; set; }
            public double Final_Lab3 { get; set; }
            public double Final_Lab4 { get; set; }
            public double Final_Quiz1 { get; set; }
            public double Final_Quiz2 { get; set; }
            public double Final_Quiz3 { get; set; }
            public double Final_Written { get; set; }
            public double Final_Project {  get; set; }
        }
        public FinaltermData Data = new FinaltermData();
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Data.Final_Ass1 = Convert.ToDouble(Final_Ass1.Text);
                Data.Final_Ass2 = Convert.ToDouble(Final_Ass2.Text);
                Data.Final_Seat1 = Convert.ToDouble(Final_Seat1.Text);
                Data.Final_Seat2 = Convert.ToDouble(Final_Seat2.Text);
                Data.Final_Rec1 = Convert.ToDouble(Final_Recitation1.Text);
                Data.Final_Rec2 = Convert.ToDouble(Final_Recitation2.Text);
                Data.Final_Lab1 = Convert.ToDouble(Final_Lab1.Text);
                Data.Final_Lab2 = Convert.ToDouble(Final_Lab2.Text);
                Data.Final_Lab3 = Convert.ToDouble(Final_Lab3.Text);
                Data.Final_Lab4 = Convert.ToDouble(Final_Lab4.Text);
                Data.Final_Quiz1 = Convert.ToDouble(Final_Quiz1.Text);
                Data.Final_Quiz2 = Convert.ToDouble(Final_Quiz2.Text);
                Data.Final_Quiz3 = Convert.ToDouble(Final_Quiz3.Text);
                Data.Final_Project = Convert.ToDouble(Final_Project.Text);
                Data.Final_Written = Convert.ToDouble(Final_Written.Text);

                this.Close();

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Final_Ass1.Clear();
            Final_Ass2.Clear();
            Final_Seat1.Clear();
            Final_Seat2.Clear();
            Final_Recitation1.Clear();
            Final_Recitation2.Clear();
            Final_Lab1.Clear();
            Final_Lab2.Clear();
            Final_Lab3.Clear();
            Final_Lab4.Clear();
            Final_Quiz1.Clear();
            Final_Quiz2.Clear();
            Final_Quiz3.Clear();
            Final_Project.Clear();
            Final_Written.Clear();
        }
    }
}
