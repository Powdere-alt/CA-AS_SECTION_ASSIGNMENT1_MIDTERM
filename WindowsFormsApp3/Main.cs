using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp3.Finals;
using static WindowsFormsApp3.Midterms;
using static WindowsFormsApp3.Prelim;

namespace WindowsFormsApp3
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        public PrelimData Data = new PrelimData();

        public double  Prelim_Final;
        public double Midterms_Final;
        public double Finals_Final;

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Prelim pre = new Prelim();
            pre.ShowDialog();
            PrelimData Data = pre.Data;

            double Class_Performance,Laboratory_Exercise, Quizess , Lab_Exam , Written_Exam;
            double Class_Performancef, Laboratory_Exercisef, Quizessf, Lab_Examf, Written_Examf;

            Class_Performance = Data.Pre_Ass1 + Data.Pre_Ass2 + Data.Pre_Seat1 + Data.Pre_Seat2 + Data.Pre_Rec1 + Data.Pre_Rec2;
            Class_Performancef = (Class_Performance / 6) * 0.10;

            Laboratory_Exercise = Data.Pre_Lab1 + Data.Pre_Lab2 + Data.Pre_Lab3 + Data.Pre_Lab4;
            Laboratory_Exercisef = (Laboratory_Exercise / 4 ) * 0.10;

            Quizess = Data.Pre_Quiz1 + Data.Pre_Quiz2 + Data.Pre_Quiz3;
            Quizessf = (Quizess / 3 ) * 0.20;

            Lab_Exam = Data.Pre_LabEx1 + Data.Pre_LabEx2;
            Lab_Examf = (Lab_Exam /2 ) * 0.20;

            Written_Exam = Data.Pre_Written;
            Written_Examf = Written_Exam * 0.40;

            Prelim_Final = Class_Performancef + Laboratory_Exercisef + Written_Examf + Quizessf + Lab_Examf;

            double text;
            text = Prelim_Final;
            textBox1.Text = text.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Midterms mid = new Midterms();
            mid.ShowDialog();
            MidtermData Data = mid.Data;

            double Class_Performance, Laboratory_Exercise, Quizess, Lab_Exam, Written_Exam;
            double Class_Performancef, Laboratory_Exercisef, Quizessf, Lab_Examf, Written_Examf;

            Class_Performance = Data.Mid_Ass1 + Data.Mid_Ass2 + Data.Mid_Seat1 + Data.Mid_Seat2 + Data.Mid_Rec1 + Data.Mid_Rec2;
            Class_Performancef = (Class_Performance / 6) * 0.10;

            Laboratory_Exercise = Data.Mid_Lab1 + Data.Mid_Lab2 + Data.Mid_Lab3 + Data.Mid_Lab4;
            Laboratory_Exercisef = (Laboratory_Exercise / 4) * 0.10;


            Quizess = Data.Mid_Quiz1 + Data.Mid_Quiz2 + Data.Mid_Quiz3;
            Quizessf = (Quizess / 3) * 0.20;

            Lab_Exam = Data.Mid_LabEx1 + Data.Mid_LabEx2;
            Lab_Examf = (Lab_Exam / 2) * 0.20;

            Written_Exam = Data.Mid_Written;
            Written_Examf = Written_Exam * 0.40;
            Midterms_Final = Class_Performancef + Laboratory_Exercisef + Written_Examf + Quizessf + Lab_Examf;

            double text;
            text = Midterms_Final;
            textBox2.Text = text.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Finals final = new Finals();
            final.ShowDialog();
            FinaltermData Data = final.Data;

            double Class_Performance, Laboratory_Exercise, Quizess, Project, Written_Exam;
            double Class_Performancef, Laboratory_Exercisef, Quizessf, Written_Examf;

            Class_Performance = Data.Final_Ass1 + Data.Final_Ass2 + Data.Final_Seat1 + Data.Final_Seat2 + Data.Final_Rec1 + Data.Final_Rec2;
            Class_Performancef = (Class_Performance / 6) * 0.10;

            Laboratory_Exercise = Data.Final_Lab1 + Data.Final_Lab2 + Data.Final_Lab3 + Data.Final_Lab4;
            Laboratory_Exercisef = (Laboratory_Exercise / 4) * 0.10;


            Quizess = Data.Final_Quiz1 + Data.Final_Quiz2 + Data.Final_Quiz3;
            Quizessf = (Quizess / 3) * 0.20;

            Project = Data.Final_Project * 0.25;

            Written_Exam = Data.Final_Written;
            Written_Examf = Written_Exam * 0.40;

            Finals_Final = Class_Performancef + Laboratory_Exercisef + Written_Examf + Quizessf + Project;
            double text;
            text = Finals_Final;
            textBox3.Text = text.ToString();

            double gg;
            gg = (Prelim_Final * 0.33 + Midterms_Final * 0.33 + Finals_Final * 0.33);
            gpa.Text = gg.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void gpa_TextChanged(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
