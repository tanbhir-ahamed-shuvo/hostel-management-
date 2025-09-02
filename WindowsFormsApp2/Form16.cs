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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace WindowsFormsApp2
{
    public partial class Form16 : Form
    {
        private Size formOriginalSize;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle l4;
        private Rectangle l5;
        private Rectangle l6;
        private Rectangle t1;
        private Rectangle t2;
        private Rectangle t3;
        public Form16()
        {
            InitializeComponent();
            this.Resize += Form8_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
           
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
            l4 = new Rectangle(label4.Location, label4.Size);
            l5 = new Rectangle(label5.Location, label5.Size);
            l6 = new Rectangle(label6.Location, label6.Size);
           
            t1 = new Rectangle(textBox1.Location, textBox1.Size);
            t2 = new Rectangle(textBox2.Location, textBox2.Size);
            t3 = new Rectangle(textBox3.Location, textBox3.Size);
            

        }
        private void Form8_Resiz(object sender, EventArgs e)
        {

            resize_Control(button1, b1);
            resize_Control(button2, b2);
            
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(label4, l4);
            resize_Control(label5, l5);
            resize_Control(label6, l6);
           
            resize_Control(textBox1, t1);
            resize_Control(textBox2, t2);
            resize_Control(textBox3, t3);
            







            ;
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

        private void Form16_Load(object sender, EventArgs e)
        {
            label1.Text = Form8.Pay;
            label5.Text = ("Pay Amount = " + Form8.TotalDue);
            label2.Text = ("Enter your "+ Form8.Pay+" No:");
            label6.Text = ("Pay Month = " + Form8.Month);
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form8 = new Form8();
            Form8 form2 = new Form8();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            form8.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if(Form8.Pay == "Bkash" || Form8.Pay == "Nagad" || Form8.Pay == "Rocket") {
            if(textBox1.Text.Length==11)
                {
                    MessageBox.Show("Your otp is 1234 .Dont share your opt or pin ");
                }
            else
                {
                    MessageBox.Show("Enter correct Number");
                }

            }
            else if(Form8.Pay =="Card")
            {
                if (textBox1.Text.Length == 17)
                {
                    MessageBox.Show("Your otp is 1234 .Dont share your opt or pin ");
                }
                else
                {
                    MessageBox.Show("Enter Correct Card Number");
                }

            }
            else
            {
                MessageBox.Show("Invalid Number");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(textBox2.Text== "1234" && textBox3.Text.Length==4)
            {
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con.Open();
                SqlCommand cmd2 = new SqlCommand("UPDATE P3 SET TotalDue = @TP,TotalPay =@TP WHERE RID = @RID ", con);
                
                cmd2.Parameters.AddWithValue("@TP", Form8.TotalDue);
                cmd2.Parameters.AddWithValue("@RID", Form8.O);

                cmd2.ExecuteNonQuery();
                con.Close();
                con.Open();
                SqlCommand cmd3 = new SqlCommand("INSERT INTO P1 (DATE,RID,PayAmount) VALUES (GETDATE(),@RID,@TP) ", con);
               
                cmd3.Parameters.AddWithValue("@RID", Form8.O);
                cmd3.Parameters.AddWithValue("@TP", Form8.TotalDue);



                cmd3.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Payment tk "+Form8.TotalDue+" to Projonmo Hostel");
            }
            else
            {
                MessageBox.Show("Enter Correct OTP OR PIN");
            }
        }
    }
    }

