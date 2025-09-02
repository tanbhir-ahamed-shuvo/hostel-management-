using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form4 : Form
    {
        private Size formOriginalSize;
        private Rectangle B1;
        private Rectangle B2;
        private Rectangle B3;
        private Rectangle L1;
        private Rectangle L3;
        private Rectangle T1;
        private Rectangle T3;
        public Form4()
        {
            InitializeComponent();
            this.Resize += Form3_Resiz;
            formOriginalSize = this.Size;
            B1 = new Rectangle(button1.Location, button1.Size);
            B2 = new Rectangle(button2.Location, button2.Size);
            B3 = new Rectangle(button3.Location, button3.Size);
            L1 = new Rectangle(label1.Location, label1.Size);
          
            L3 = new Rectangle(label3.Location, label3.Size);
            T1 = new Rectangle(textBox1.Location, textBox1.Size);
            T3 = new Rectangle(textBox3.Location, textBox3.Size);



        }
        private void Form3_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, B1);
            resize_Control(button2, B2);
            resize_Control(button3, B3);
            resize_Control(label1, L1);
            resize_Control(label3, L3);
            resize_Control(textBox1, T1);
            resize_Control(textBox3, T3);
        }
        private void resize_Control(Control c, Rectangle r)
        {
            float xRatio = (float)(this.Width) / (float)(formOriginalSize.Width);
            float yRatio = (float)(this.Height) / (float)(formOriginalSize.Height);
            int newX = (int)(r.X * xRatio);
            int newY = (int)(r.Y * yRatio);

            int newWidth = (int)(r.Width * xRatio);
            int newHeight = (int)(r.Height * yRatio);

            c.Location = new Point(newX, newY);
            c.Size = new Size(newWidth, newHeight);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 F2 = new Form2();
            F2.Tag = this;
            F2.StartPosition = FormStartPosition.Manual;
            F2.Location = this.Location;
            Form2 form2 = new Form2();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox3.Text == "1234")
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Username,Password FROM login WHERE Email = @Email;", con);
                    cmd.Parameters.AddWithValue("@Email", textBox1.Text);
                    cmd.ExecuteNonQuery();
                    SqlDataReader P = cmd.ExecuteReader();
                    P.Read();
                    string A = (P["Username"].ToString());
                    string C = (P["Password"].ToString());
                    MessageBox.Show("Your Username is " + A + ". And Password is " + C);
                    con.Close();
                    this.Hide();
                    Form2 F2 = new Form2();
                    F2.Tag = this;
                    F2.StartPosition = FormStartPosition.Manual;
                    F2.Location = this.Location;
                   

                    Form2 form2 = new Form2();

                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        form2.WindowState = FormWindowState.Maximized;
                    }

                    this.Hide();
                    form2.ShowDialog();
                    F2.Show();
                }
                else
                {
                    MessageBox.Show("Invalid OTP");
                }
            }
            catch
            {
                MessageBox.Show("Verify Email First");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Email FROM login WHERE Email = @Email;", con);
                cmd.Parameters.AddWithValue("@Email", textBox1.Text);
                cmd.ExecuteNonQuery();
                SqlDataReader P = cmd.ExecuteReader();
                P.Read();
                string A = (P["Email"].ToString());
                MessageBox.Show("Your OTP is 1234 . Do not share your OTP or PIN with others");
                con.Close();
            }
            catch
            {
                MessageBox.Show("Invalid Email");
            }
           
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
