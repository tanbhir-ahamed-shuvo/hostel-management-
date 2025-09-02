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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form6 : Form
    {
        private Size formOriginalSize;
        private Rectangle t1;
        private Rectangle t2;
        private Rectangle t4;
        private Rectangle t5;
        private Rectangle t6;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle l4;
        private Rectangle l5;
        private Rectangle l6;
        private Rectangle l7;
        private Rectangle l8;
        private Rectangle l9;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle b3;
        private Rectangle d1;
        private Rectangle p1;
        private Rectangle c1;

        public Form6()
        {

            InitializeComponent();
            this.Resize += Form6_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            b3 = new Rectangle(button3.Location, button3.Size);
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
            l4 = new Rectangle(label4.Location, label4.Size);
            l5 = new Rectangle(label5.Location, label5.Size);
            l6 = new Rectangle(label6.Location, label6.Size);
            l7 = new Rectangle(label7.Location, label7.Size);
            l8 = new Rectangle(label8.Location, label8.Size);
            l9 = new Rectangle(label9.Location, label9.Size);
            t1 = new Rectangle(textBox1.Location, textBox1.Size);
            t2 = new Rectangle(textBox2.Location,textBox2.Size);
            t4 = new Rectangle(textBox4.Location, textBox4.Size);
            t5 = new Rectangle(textBox5.Location, textBox5.Size);
            t6 = new Rectangle(textBox6.Location, textBox6.Size);
            d1 = new Rectangle(dateTimePicker1.Location,dateTimePicker1.Size);
            p1 = new Rectangle(pictureBox1.Location,pictureBox1.Size);
            c1 = new Rectangle(comboBox1.Location,comboBox1.Size);


        }
        private void Form6_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, b1);
            resize_Control(button2, b2);
            resize_Control(button3, b3);
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(label4, l4);
            resize_Control(label5, l5);
            resize_Control(label6, l6);
            resize_Control(label7, l7);
            resize_Control(label8, l8);
            resize_Control(label9, l9);
            resize_Control(textBox1, t1);
            resize_Control(textBox2, t2);
            resize_Control(textBox4, t4);
            resize_Control(textBox5, t5);
            resize_Control(textBox6, t6);
            resize_Control(dateTimePicker1, d1);
            resize_Control(pictureBox1, p1);
            resize_Control(comboBox1, c1);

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


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length==0 || textBox2.Text.Length==0 || textBox4.Text.Length == 0 || textBox5.Text.Length == 0 || textBox6.Text.Length == 0 || comboBox1.Text.Length == 0|| pictureBox1.Image == null)
            {
                MessageBox.Show("Fill all info");
            }
            else
            {
                if (textBox2.Text.Length == 17)
                {

                    SqlConnection con1 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                    con1.Open();
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) AS COUNT FROM R WHERE BirthC = @BirthC", con1);

                    cmd2.Parameters.AddWithValue("@BirthC", textBox2.Text);
                    cmd2.ExecuteNonQuery();
                    SqlDataReader P = cmd2.ExecuteReader();
                    P.Read();
                    string A = (P["COUNT"].ToString());
                    int Count = int.Parse(A);
                    if ( Count == 0)
                    {
                        string tt = textBox6.Text;
                        if (tt.StartsWith("13") || tt.StartsWith("14") || tt.StartsWith("15") || tt.StartsWith("16") || tt.StartsWith("17") || tt.StartsWith("18") || tt.StartsWith("19"))
                        {
                            SqlConnection con3 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                            con3.Open();
                            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) AS COUNT1 FROM R WHERE Phone = '+880'+@Phone", con3);

                            cmd3.Parameters.AddWithValue("@Phone", textBox6.Text);
                            cmd3.ExecuteNonQuery();
                            SqlDataReader Pp = cmd3.ExecuteReader();
                            Pp.Read();
                            string Aa = (Pp["COUNT1"].ToString());
                            int Count1 = int.Parse(Aa);
                            if (textBox6.Text.Length == 10 && Count1 == 0)
                            {
                                Image i = pictureBox1.Image;
                                ImageConverter Converter = new ImageConverter();
                                var ImageConverter = Converter.ConvertTo(i, typeof(byte[]));
                                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                                con.Open();
                                SqlCommand cmd = new SqlCommand("INSERT INTO R(Name,DOB,BirthC,Email,Gender,University,Address,Phone,Image)" +
                                "VALUES(@Name,@DOB,@BirthC,@Email,@Gender,@University,@Address,'+880'+@Phone,@Image)", con);
                                cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                                cmd.Parameters.AddWithValue("@DOB", dateTimePicker1.Text);
                                cmd.Parameters.AddWithValue("@BirthC", textBox2.Text);
                                cmd.Parameters.AddWithValue("@Email", Form2.E);
                                cmd.Parameters.AddWithValue("@Gender", comboBox1.Text);
                                cmd.Parameters.AddWithValue("@University", textBox4.Text);
                                cmd.Parameters.AddWithValue("@Address", textBox5.Text);
                                cmd.Parameters.AddWithValue("@Phone", textBox6.Text);
                                cmd.Parameters.AddWithValue("@Image", ImageConverter);


                                cmd.ExecuteNonQuery();
                                con.Close();

                                MessageBox.Show("Request Send");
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

                                this.Hide();
                                form2.ShowDialog();
                                F5.Show();
                            }
                            else if (Count1 > 0)
                            {
                                MessageBox.Show("Phone no already taken");
                            }
                            else
                            {
                                MessageBox.Show("Invalid phone no");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid phone no");
                        }
                    }
                    else if (Count > 0)
                    {
                        MessageBox.Show("Birth certificate number already taken");
                    }
                    else
                    {
                        MessageBox.Show("Birth certificate number is incorrect");
                    }
                }
                else
                {
                    MessageBox.Show("Birth certificate number is incorrect");
                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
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

            this.Hide();
            form2.ShowDialog();
            F5.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            label4.Text = "Email :     " + Form2.E;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Open Image";
            openFileDialog.Filter = "Image Files(*.JPG;*.PNG;*.GIF)|*JPG;*PNG;*GIF";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
