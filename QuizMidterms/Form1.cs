using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizMidterms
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

        private void btnClassmates_Click(object sender, EventArgs e)
        {
            string[] classmates = { "Syra", "Tiffany", "Janel", "Venice", "Asiana", "Maryleen" };
            string output = "Classmates: \n";

            foreach (string name in classmates)
            {
                output += name + "\n";
            }
            MessageBox.Show(output);


        }

        private void btnLetters_Click(object sender, EventArgs e)
        {
            string[,] letters =
                {
                   {"A", "B", "C" },
                   {"D", "E", "F" }
                };
            string output = "2D Array Letters: \n";

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    output += letters[i, j] + " ";
                }
                output += "\n";
            }
            MessageBox.Show(output);
               
        }

        private void btnMessage_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text;

            if (message.ToLower().Contains("hello"))
            {
                MessageBox.Show("The message contains 'Hello' ");
            }
            else
            {
                MessageBox.Show("The message does not contains 'Hello' ");
            }
        }
    }
}
