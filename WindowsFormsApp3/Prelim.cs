using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Prelim : Form
    {
        public Prelim()
        {
            InitializeComponent();

        }
        public class PrelimData
        {
            public double Pre_Ass1 { get; set; }
            public double Pre_Ass2 { get; set; }
            public double Pre_Seat1 { get; set; }
            public double Pre_Seat2 { get; set; }
            public double Pre_Rec1 { get; set; }
            public double Pre_Rec2 { get; set; }
            public double Pre_Lab1 { get; set; }
            public double Pre_Lab2 { get; set; }
            public double Pre_Lab3 { get; set; }
            public double Pre_Lab4 { get; set; }
            public double Pre_Quiz1 { get; set; }
            public double Pre_Quiz2 { get; set; }
            public double Pre_Quiz3 { get; set; }
            public double Pre_LabEx1 { get; set; }
            public double Pre_LabEx2 { get; set; }
            public double Pre_Written { get; set; }
        }
        public PrelimData Data = new PrelimData();
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Pre_Ass1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try {
                Data.Pre_Ass1 = Convert.ToDouble(Pre_Ass1.Text);
                Data.Pre_Ass2 = Convert.ToDouble(Pre_Ass2.Text);
                Data.Pre_Seat1 = Convert.ToDouble(Pre_Seat1.Text);
                Data.Pre_Seat2 = Convert.ToDouble(Pre_Seat2.Text);
                Data.Pre_Rec1 = Convert.ToDouble(Pre_Recitation1.Text);
                Data.Pre_Rec2 = Convert.ToDouble(Pre_Recitation2.Text);
                Data.Pre_Lab1 = Convert.ToDouble(Pre_Lab1.Text);
                Data.Pre_Lab2 = Convert.ToDouble(Pre_Lab2.Text);
                Data.Pre_Lab3 = Convert.ToDouble(Pre_Lab3.Text);
                Data.Pre_Lab4 = Convert.ToDouble(Pre_Lab4.Text);
                Data.Pre_Quiz1 = Convert.ToDouble(Pre_Quiz1.Text);
                Data.Pre_Quiz2 = Convert.ToDouble(Pre_Quiz2.Text);
                Data.Pre_Quiz3 = Convert.ToDouble(Pre_Quiz3.Text);
                Data.Pre_LabEx1 = Convert.ToDouble(Pre_LaboratoryEx1.Text);
                Data.Pre_LabEx2 = Convert.ToDouble(Pre_LaboratoryEx2.Text);
                Data.Pre_Written = Convert.ToDouble(Pre_Written.Text);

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
        private void Pre_Lab1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Pre_Ass1.Clear();
            Pre_Ass2.Clear();
            Pre_Seat1.Clear();
            Pre_Seat2.Clear();
            Pre_Recitation1.Clear();
            Pre_Recitation2.Clear();
            Pre_Lab1.Clear();
            Pre_Lab2.Clear();
            Pre_Lab3.Clear();
            Pre_Lab4.Clear();
            Pre_Quiz1.Clear();
            Pre_Quiz2.Clear();
            Pre_Quiz3.Clear();
            Pre_LaboratoryEx1.Clear();
            Pre_LaboratoryEx2.Clear();
            Pre_Written.Clear();
        }
    }
    }

