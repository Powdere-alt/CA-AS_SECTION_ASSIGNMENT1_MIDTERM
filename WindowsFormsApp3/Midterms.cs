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
    public partial class Midterms : Form
    {
        public Midterms()
        {
            InitializeComponent();
        }

        private void Mid_Lab1_TextChanged(object sender, EventArgs e)
        {

        }
        public class MidtermData
        {
            public double Mid_Ass1 { get; set; }
            public double Mid_Ass2 { get; set; }
            public double Mid_Seat1 { get; set; }
            public double Mid_Seat2 { get; set; }
            public double Mid_Rec1 { get; set; }
            public double Mid_Rec2 { get; set; }
            public double Mid_Lab1 { get; set; }
            public double Mid_Lab2 { get; set; }
            public double Mid_Lab3 { get; set; }
            public double Mid_Lab4 { get; set; }
            public double Mid_Quiz1 { get; set; }
            public double Mid_Quiz2 { get; set; }
            public double Mid_Quiz3 { get; set; }
            public double Mid_LabEx1 { get; set; }
            public double Mid_LabEx2 { get; set; }
            public double Mid_Written { get; set; }
        }
        public MidtermData Data = new MidtermData();
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Data.Mid_Ass1 = Convert.ToDouble(Mid_Ass1.Text);
                Data.Mid_Ass2 = Convert.ToDouble(Mid_Ass2.Text);
                Data.Mid_Seat1 = Convert.ToDouble(Mid_Seat1.Text);
                Data.Mid_Seat2 = Convert.ToDouble(Mid_Seat2.Text);
                Data.Mid_Rec1 = Convert.ToDouble(Mid_Recitation1.Text);
                Data.Mid_Rec2 = Convert.ToDouble(Mid_Recitation2.Text);

                Data.Mid_Lab1 = Convert.ToDouble(Mid_Lab1.Text);
                Data.Mid_Lab2 = Convert.ToDouble(Mid_Lab2.Text);
                Data.Mid_Lab3 = Convert.ToDouble(Mid_Lab3.Text);
                Data.Mid_Lab4 = Convert.ToDouble(Mid_Lab4.Text);
                Data.Mid_Quiz1 = Convert.ToDouble(Mid_Quiz1.Text);
                Data.Mid_Quiz2 = Convert.ToDouble(Mid_Quiz2.Text);
                Data.Mid_Quiz3 = Convert.ToDouble(Mid_Quiz3.Text);
                Data.Mid_LabEx1 = Convert.ToDouble(Mid_LaboratoryEx1.Text);
                Data.Mid_LabEx2 = Convert.ToDouble(Mid_LaboratoryEx2.Text);
                Data.Mid_Written = Convert.ToDouble(Mid_Written.Text);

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
            Mid_Ass1.Clear();
            Mid_Ass2.Clear();
            Mid_Seat1.Clear();
            Mid_Seat2.Clear();
            Mid_Recitation1.Clear();
            Mid_Recitation2.Clear();
            Mid_Lab1.Clear();
            Mid_Lab2.Clear();
            Mid_Lab3.Clear();
            Mid_Lab4.Clear();
            Mid_Quiz1.Clear();
            Mid_Quiz2.Clear();
            Mid_Quiz3.Clear();
            Mid_LaboratoryEx1.Clear();
            Mid_LaboratoryEx2.Clear();
            Mid_Written.Clear();
        }
    }
    }

