using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Castillo_WindowsFormsApplication
{
    public partial class Form1 : Form
    {
        string _imagePath = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                progressBar1.Refresh();
                System.Threading.Thread.Sleep(10);

            }
                try
                {
                    if (textBox1.Text == "" && textBox2.Text == "")
                    {
                        MessageBox.Show("pLEASE ENTER SOMETHIUNBG");
                    }

                    string name = textBox1.Text;
                    int age = Convert.ToInt32(textBox2.Text);

                    label1.Text = "Name: " + name + ", " + "Age: " + age;
                    pictureBox1.Image = Image.FromFile(_imagePath);
                    tabControl1.SelectedTab = tabPage3;

                    tabControl1.SelectedIndex = 1;
                    textBox1.Clear();
                    textBox2.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("something went wrong: " + ex.Message + "\n" + ex.StackTrace);
                }

            
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog ();
            openFileDialog.Filter = "Image Files|*.jpeg;*.jpg;*.png;";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _imagePath = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(_imagePath);
                tabControl1.SelectedTab = tabPage3;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
