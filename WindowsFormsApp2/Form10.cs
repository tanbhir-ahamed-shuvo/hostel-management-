using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form10 : Form
    {
        private Size formOriginalSize;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle l4;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle b3;
        private Rectangle b4;
        private Rectangle b5;
        private Rectangle p1;
        private Rectangle t1;
        private Rectangle t2;
        public Form10()
        {
            InitializeComponent();
            this.Resize += Form9_Resiz;
            formOriginalSize = this.Size;
            p1 = new Rectangle(pictureBox1.Location, pictureBox1.Size);
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            b3 = new Rectangle(button3.Location, button3.Size);
            b4 = new Rectangle(button4.Location, button4.Size);
            b5 = new Rectangle(button5.Location, button5.Size);
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
            l4 = new Rectangle(label4.Location, label4.Size);
            t1 = new Rectangle(textBox1.Location, textBox1.Size);
            t2 = new Rectangle(textBox2.Location, textBox2.Size);

        }
        private void Form9_Resiz(object sender, EventArgs e)
        {
            resize_Control(pictureBox1, p1);
            resize_Control(button1, b1);
            resize_Control(button2, b2);
            resize_Control(button3, b3);
            resize_Control(button4, b4);
            resize_Control(button5, b5);
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(label4, l4);
            resize_Control(textBox1, t1);
            resize_Control(textBox2, t2);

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
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Open Image";
            openFileDialog.Filter = "Image Files(*.JPG;*.PNG;*.GIF)|*.JPG;*.PNG;*.GIF";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = System.Drawing.Image.FromFile(openFileDialog.FileName);
            }
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            label3.Text = "Name:     " + Form8.N;

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            if(pictureBox1.Image==null)
            {
                MessageBox.Show("Select Image First");
            }
            else
            {
                Image i = pictureBox1.Image;
                ImageConverter Converter = new ImageConverter();
                var ImageConverter = Converter.ConvertTo(i, typeof(byte[]));
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();

                SqlCommand cmd = new SqlCommand("UPDATE R SET Image = @E1 WHERE Phone = @E2", con);
                cmd.Parameters.AddWithValue("@E1", ImageConverter);
                cmd.Parameters.AddWithValue("@E2", Form8.P);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Image Updated");
                MessageBox.Show("Select Image First");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            if (email.Contains("@") && email.EndsWith(".com"))
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();
                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) AS COUNT FROM Login WHERE Email =@Email ", con);
                cmd2.Parameters.AddWithValue("@Email", textBox1.Text);
                cmd2.ExecuteNonQuery();
                SqlDataReader P = cmd2.ExecuteReader();
                P.Read();
                string A = (P["COUNT"].ToString());
                int Count = int.Parse(A);

                if (Count > 0)
                {
                    MessageBox.Show(" Email already taken");
                }
                else
                {
                    con.Close();
                    con.Open();

                    SqlCommand cmd = new SqlCommand("UPDATE R SET Email = @E1 WHERE Email = @E2", con);
                    cmd.Parameters.AddWithValue("@E1", textBox1.Text);
                    cmd.Parameters.AddWithValue("@E2", Form2.E);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    con.Open();
                    SqlCommand cmd3 = new SqlCommand("UPDATE Login SET Email = @E1 WHERE Email = @E2", con);
                    cmd3.Parameters.AddWithValue("@E1", textBox1.Text);
                    cmd3.Parameters.AddWithValue("@E2", Form2.E);
                    cmd3.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Email Updated");
                }
            }
            else
            {
                MessageBox.Show("Invalid Email Formation");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string tt = textBox2.Text;
            if (tt.StartsWith("13") || tt.StartsWith("14") || tt.StartsWith("15") || tt.StartsWith("16") || tt.StartsWith("17") || tt.StartsWith("18") || tt.StartsWith("19"))
            {
                SqlConnection con3 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con3.Open();
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) AS COUNT1 FROM R WHERE Phone = '+880'+@Phone", con3);

                cmd3.Parameters.AddWithValue("@Phone", textBox2.Text);
                cmd3.ExecuteNonQuery();
                SqlDataReader Pp = cmd3.ExecuteReader();
                Pp.Read();
                string Aa = (Pp["COUNT1"].ToString());
                int Count1 = int.Parse(Aa);
                if (textBox2.Text.Length == 10 && Count1 == 0)
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                    con.Open();

                    SqlCommand cmd = new SqlCommand("UPDATE R SET Phone = '+880'+@E1 WHERE Phone = @E2", con);
                    cmd.Parameters.AddWithValue("@E1", textBox2.Text);
                    cmd.Parameters.AddWithValue("@E2", Form8.P);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Phone No. Updated");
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

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form8 = new Form8();
            form8.Tag = this;
            form8.StartPosition = FormStartPosition.Manual;
            form8.Location = this.Location;
            Form8 form2 = new Form8();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            form8.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
