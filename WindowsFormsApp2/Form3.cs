using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        private Size formOriginalSize;
        private Rectangle B1;
        private Rectangle B2;
        private Rectangle L1;
        private Rectangle L2;
        private Rectangle L3;
        private Rectangle L4;
        private Rectangle T1;
        private Rectangle T2;
        private Rectangle T3;
        private Rectangle T4;
        private Rectangle c1;
        private Rectangle c2;
        public Form3()
        {
            InitializeComponent();
            this.Resize += Form3_Resiz;
            formOriginalSize = this.Size;
            B1 = new Rectangle(button1.Location, button1.Size);
            B2 = new Rectangle(button2.Location, button2.Size);
            L1 = new Rectangle(label1.Location, label1.Size);
            L2 = new Rectangle(label2.Location, label2.Size);
            L3 = new Rectangle(label3.Location, label3.Size);
            L4 = new Rectangle(label4.Location, label4.Size);
            T1 = new Rectangle(textBox1.Location, textBox1.Size);
            T2 = new Rectangle(textBox2.Location, textBox2.Size);
            T3 = new Rectangle(textBox3.Location, textBox3.Size);
            T4 = new Rectangle(textBox4.Location, textBox4.Size);
            c1 = new Rectangle(checkBox1.Location, checkBox1.Size);
            c2=new Rectangle(checkBox2.Location, checkBox2.Size);



        }
        static bool IsStrongPassword(string password)
        {
            
            Regex uppercaseRegex = new Regex(@"[A-Z]");
            Regex specialCharRegex = new Regex(@"[!@#$%^&*()_+{}\[\]:;<>,.?~]");

           
            bool hasUppercase = uppercaseRegex.IsMatch(password);
            bool hasSpecialChar = specialCharRegex.IsMatch(password);

            return hasUppercase && hasSpecialChar;
        }
        private void Form3_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, B1);
            resize_Control(button2, B2);
            resize_Control(label1, L1);
            resize_Control(label2, L2);
            resize_Control(label3, L3);
            resize_Control(label4, L4);
            resize_Control(textBox1, T1);
            resize_Control(textBox2, T2);
            resize_Control(textBox3, T3);
            resize_Control(textBox4, T4);
            resize_Control(checkBox1, c1);
            resize_Control(checkBox2, c2);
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string p = textBox2.Text;
            TextBox textBox = (TextBox)sender;

           
            Regex uppercaseRegex = new Regex(@"[A-Z]");
            Regex specialCharRegex = new Regex(@"[!@#$%^&*()_+{}\[\]:;<>,.?~]");

            bool hasUppercase = uppercaseRegex.IsMatch(textBox.Text);
            bool hasSpecialChar = specialCharRegex.IsMatch(textBox.Text);

            if (hasUppercase && hasSpecialChar&&p.Length>7)
            {
                textBox.BackColor = Color.Green; 
            }
            else
            {
                textBox.BackColor = Color.OrangeRed;  
            }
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
            string email = textBox1.Text;
            string u=textBox3.Text;
            string p =textBox2.Text;
            if (email.Contains("@") && email.EndsWith(".com"))
            {
                if (u.Length > 7)
                {

                    if (p.Length > 7 && IsStrongPassword(p))
                    {
                        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                        con.Open();
                        SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) AS COUNT FROM Login WHERE Email =@Email OR Username = @Username", con);
                        cmd2.Parameters.AddWithValue("@Email", textBox1.Text);
                        cmd2.Parameters.AddWithValue("@Username", textBox3.Text);
                        cmd2.ExecuteNonQuery();
                        SqlDataReader P = cmd2.ExecuteReader();
                        P.Read();
                        string A = (P["COUNT"].ToString());
                        int Count = int.Parse(A);

                        if (Count > 0)
                        {
                            MessageBox.Show("Username OR Email already taken");
                        }
                        else
                        {
                            if (textBox2.Text == textBox4.Text)
                            {
                                con.Close();
                                con.Open();
                                SqlCommand cmd = new SqlCommand("INSERT INTO login(Email,Username,Password) VALUES(@Email,@Username,@Password)", con);
                                cmd.Parameters.AddWithValue("@Email", textBox1.Text);
                                cmd.Parameters.AddWithValue("@Username", textBox3.Text);
                                cmd.Parameters.AddWithValue("@Password", textBox2.Text);

                                cmd.ExecuteNonQuery();
                                con.Close();

                                MessageBox.Show("Inserted");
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
                                MessageBox.Show("Password does not match");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Password Must contain a special characters and upercase also it cant be less then 8");
                    }
                }
                else
                {
                    MessageBox.Show("Username cannot be less then 8 cherecter");
                }
            }
            else
            {
                MessageBox.Show("Invalid Email Formation");
            }

            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            TextBox textBox = (TextBox)sender;

           
         

            if (email.Contains("@") && email.EndsWith(".com"))
            {
                textBox.BackColor = Color.Green;
            }
            else
            {
                textBox.BackColor = Color.OrangeRed;   
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string u = textBox3.Text;
            TextBox textBox = (TextBox)sender;

           

          

            if (u.Length > 7)
            {
                textBox.BackColor = Color.Green; 
            }
            else
            {
                textBox.BackColor = Color.OrangeRed;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox2.Checked)
            {
                textBox4.UseSystemPasswordChar = false;
            }
            else
            {
                textBox4.UseSystemPasswordChar = true;
            }
        }
    }
}
