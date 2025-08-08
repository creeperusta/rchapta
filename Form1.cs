using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rchapta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random Random = new Random();

        private void login_Click(object sender, EventArgs e)
        {
            if (chaptatxt.Text == chapta.Text)
            {
                MessageBox.Show("Login Successful");
            }
            else
            {
                MessageBox.Show("Login Failed");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string chaptaletter;
            string[] letter = {
                "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", 
                "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
                "U", "V", "W", "X", "Y", "Z"
            };

            int sembolicletter = Random.Next(0, letter.Length);
            chaptaletter = letter[sembolicletter];
            string number;
            string[] numbersembolic = {
                "0", "1", "2", "3", "4", "5", "6", "7", "8", "9"
            };
            int sembolicnumber = Random.Next(0, numbersembolic.Length);
            number = numbersembolic[sembolicnumber];
            chapta.Text = number + letter.ToString();
        }
    }
}
