using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form5 : Form
    {
        private Size formOriginalSize;
        private Rectangle B1;
        private Rectangle B2;
        private Rectangle B3;
        private Rectangle L1;
        public Form5()
        {
            InitializeComponent();
            this.Resize += Form5_Resiz;
            formOriginalSize = this.Size;
            B1 = new Rectangle(button1.Location, button1.Size);
            B2 = new Rectangle(button2.Location, button2.Size); 
            B3 = new Rectangle(button3.Location, button3.Size);
            L1 = new Rectangle(label1.Location, label1.Size);
        }
        private void Form5_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, B1);
            resize_Control(button2, B2);
            resize_Control(button3, B3);
            resize_Control(label1, L1);
            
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

        private void button1_Click(object sender, EventArgs e)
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

        private void Form5_Load(object sender, EventArgs e)
        {
            label1.Text = "username= " + Form2.un;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Email FROM login WHERE Username = @Username;", con);
                cmd.Parameters.AddWithValue("@Username", Form2.un);
                cmd.ExecuteNonQuery();
                SqlDataReader P = cmd.ExecuteReader();
                P.Read();
                string A = (P["Email"].ToString());
                SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con2.Open();
                SqlCommand cmd2 = new SqlCommand("SELECT Status FROM R WHERE Email = @Email;", con2);
                cmd2.Parameters.AddWithValue("@Email", A);
                cmd2.ExecuteNonQuery();
                SqlDataReader q = cmd2.ExecuteReader();
                q.Read();
                string B = (q["Status"].ToString());

                MessageBox.Show("You already Requested");

                con2.Close();
            }
            catch
            {
                this.Hide();
                Form6 F6 = new Form6();
                F6.Tag = this;
                F6.StartPosition = FormStartPosition.Manual;
                F6.Location = this.Location;
                Form6 form2 = new Form6();

                if (this.WindowState == FormWindowState.Maximized)
                {
                    form2.WindowState = FormWindowState.Maximized;
                }

                this.Hide();
                form2.ShowDialog();
                F6.Show(); ;
            }
         
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Email FROM login WHERE Username = @Username;", con);
                cmd.Parameters.AddWithValue("@Username", Form2.un);
                cmd.ExecuteNonQuery();
                SqlDataReader P = cmd.ExecuteReader();
                P.Read();
                string A = (P["Email"].ToString());
                SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con2.Open();
                SqlCommand cmd2 = new SqlCommand("SELECT Status FROM R WHERE Email = @Email;", con2);
                cmd2.Parameters.AddWithValue("@Email", A);
                cmd2.ExecuteNonQuery();
                SqlDataReader q = cmd2.ExecuteReader();
                q.Read();
                string B = (q["Status"].ToString());

                MessageBox.Show("Your Request is " + B);

                con2.Close();
            }
            catch 
            {
                MessageBox.Show("Request not found");
            }
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
