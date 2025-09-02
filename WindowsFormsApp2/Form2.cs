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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        private Size formOriginalSize;
        private Rectangle B1;
        private Rectangle B2;
        private Rectangle B3;
        private Rectangle B4;
        private Rectangle B5;
        private Rectangle L1;
        private Rectangle L2;
        private Rectangle T1;
        private Rectangle T2;
        private Rectangle c1;
        public static string un;
        public static string B;
        public static string E;
       


        public Form2()
        {

            InitializeComponent();
            this.Resize += Form2_Resiz;
            formOriginalSize = this.Size;
            B1 = new Rectangle(button1.Location, button1.Size);
            B2 = new Rectangle(button2.Location, button2.Size);
            B3 = new Rectangle(button3.Location, button3.Size);
            B4 = new Rectangle(button4.Location, button4.Size);
            B5 = new Rectangle(button5.Location, button5.Size);
            L1 = new Rectangle(label2.Location, label2.Size);
            L2 = new Rectangle(label3.Location, label3.Size);
            T1 = new Rectangle(textBox1.Location, textBox1.Size);
            T2 = new Rectangle(textBox2.Location, textBox2.Size);
            c1= new Rectangle(checkBox1.Location, checkBox1.Size);
            



        }
        private void ShowPassword(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '\0';
        }
        private void HidePassword(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }
        private void Form2_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, B1);
            resize_Control(button2, B2);
            resize_Control(button3, B3);
            resize_Control(button4, B4);
            resize_Control(button5, B5);
            resize_Control(label2, L1);
            resize_Control(label3, L2);
            resize_Control(textBox1, T1);
            resize_Control(textBox2, T2);
            resize_Control(checkBox1, c1);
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


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 F3 = new Form3();
            Form3 form2 = new Form3();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F3.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 F1 = new Form1();
            F1.Tag = this;
            F1.StartPosition = FormStartPosition.Manual;
            F1.Location = this.Location;
            Form1 form2 = new Form1();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 F4 = new Form4();
            F4.Tag = this;
            F4.StartPosition = FormStartPosition.Manual;
            F4.Location = this.Location;
            Form4 form2 = new Form4();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F4.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "hsuper")
            {
                if (textBox2.Text == "hsuper")
                {
                    MessageBox.Show("Login successful!");
                    this.Hide();
                    Form7 F7 = new Form7();
                    Form7 form2 = new Form7();

                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        form2.WindowState = FormWindowState.Maximized;
                    }

                    this.Hide();
                    form2.ShowDialog();
                    F7.Show();
                }
                else
                {
                    MessageBox.Show("Invalid password!");
                }
            }
            else if(textBox1.Text == "admin")
            {
                if (textBox2.Text == "admin")
                {
                    MessageBox.Show("Login successful!");
                    this.Hide();
                    Form17 F17 = new Form17();
                    Form17 form17 = new Form17();

                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        form17.WindowState = FormWindowState.Maximized;
                    }

                    this.Hide();
                    form17.ShowDialog();
                    F17.Show();
                }
                else
                {
                    MessageBox.Show("Invalid password!");
                }
            }
            else if (textBox1.Text == "1001" || 
                textBox1.Text == "1002" ||
                textBox1.Text == "1003" || 
                textBox1.Text == "1004" )
            {
                if(textBox2.Text == "1234")
                {
                    un = textBox1.Text;
                    MessageBox.Show("Login successful!");
                    this.Hide();
                    Form9 F9 = new Form9();
                    Form9 form2 = new Form9();

                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        form2.WindowState = FormWindowState.Maximized;
                    }

                    this.Hide();
                    form2.ShowDialog();
                    F9.Show();
                }
                else
                {
                    MessageBox.Show("Invalid password!");
                }
            }
            else if(textBox1.Text=="mmanager")
            {
                if(textBox2.Text== "mmanager")
                {
                   
                    MessageBox.Show("Login successful!");
                    this.Hide();
                    Form13 F13 = new Form13();
                    Form13 form2 = new Form13();

                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        form2.WindowState = FormWindowState.Maximized;
                    }

                    this.Hide();
                    form2.ShowDialog();
                    F13.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Password");
                }
            }
            else
            {
                try
                {

                    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM login WHERE Username = @Username;", con);
                    cmd.Parameters.AddWithValue("@Username", textBox1.Text);
                    cmd.ExecuteNonQuery();
                    SqlDataReader P = cmd.ExecuteReader();
                    P.Read();
                    string A = (P["Password"].ToString());
                    E = (P["Email"].ToString());
                    

                    if (textBox2.Text != null)
                    {
                        if (textBox2.Text == A)
                        {
                            try
                            {
                                SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                                con2.Open();
                                SqlCommand cmd2 = new SqlCommand("SELECT Email FROM login WHERE Username = @Username;", con2);
                                cmd2.Parameters.AddWithValue("@Username", textBox1.Text);
                                cmd2.ExecuteNonQuery();
                                SqlDataReader Q = cmd2.ExecuteReader();
                                Q.Read();
                                string X = (Q["Email"].ToString());
                                SqlConnection con3 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                                con3.Open();
                                SqlCommand cmd3 = new SqlCommand("SELECT Status FROM R WHERE Email = @Email;", con3);
                                cmd3.Parameters.AddWithValue("@Email", X);
                                cmd3.ExecuteNonQuery();
                                
                                SqlDataReader q = cmd3.ExecuteReader();
                                q.Read();
                                string B = (q["Status"].ToString());


                                if (B == "Accepted")
                                {
                                    un = textBox1.Text;
                                    MessageBox.Show("Login successful!");
                                    this.Hide();
                                    Form8 F8 = new Form8();
                                    F8.Tag = this;
                                    F8.StartPosition = FormStartPosition.Manual;
                                    F8.Location = this.Location;
                                    Form8 form2 = new Form8();

                                    if (this.WindowState == FormWindowState.Maximized)
                                    {
                                        form2.WindowState = FormWindowState.Maximized;
                                    }

                                    this.Hide();
                                    form2.ShowDialog();
                                    F8.Show();
                                    

                                }
                                else
                                {
                                    un = textBox1.Text;
                                    MessageBox.Show("Login successful!");
                                    this.Hide();
                                    Form5 F5 = new Form5();
                                    F5.Tag = this;
                                    F5.StartPosition = FormStartPosition.Manual;
                                    F5.Location = this.Location;
                                    Form5 form2 = new Form5();

                                    if (this.WindowState == FormWindowState.Maximized)
                                    {
                                        form2.WindowState = FormWindowState.Maximized;
                                    }
                                    this.Hide() ;
                                    form2.ShowDialog();
                                    F5.Show();

                                }

                                con3.Close();
                            }
                            catch
                            {
                                un = textBox1.Text;
                                MessageBox.Show("Login successful!");
                                this.Hide();
                                Form5 F5 = new Form5();
                                Form5 form2 = new Form5();

                                if (this.WindowState == FormWindowState.Maximized)
                                {
                                    form2.WindowState = FormWindowState.Maximized;
                                }

                                this.Hide();
                                form2.ShowDialog();
                                F5.Show();
                            }
                        }

                        else
                        {
                            MessageBox.Show("Invalid password!");
                        }
                    }
                    else
                    {

                        MessageBox.Show("User does not exist!");
                    }
                    con.Close();
                }
                catch
                {
                    MessageBox.Show("User does not exist!");
                }
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            textBox2.Font = new Font(textBox2.Font.FontFamily, textBox2.Font.Size);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

      

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {

                textBox2.UseSystemPasswordChar = false;
                textBox2.Text = textBox2.Text;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }
    }
        
}


