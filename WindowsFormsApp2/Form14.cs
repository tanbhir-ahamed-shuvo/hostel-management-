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
    public partial class Form14 : Form
    {
        private Size formOriginalSize;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle t1;
        private Rectangle c1;
        private Rectangle c2;
        private Rectangle d1;
        public Form14()
        {
            InitializeComponent();
            BindData();
            Fillcombo();
            this.Resize += Form8_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
           
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
           
            t1 = new Rectangle(textBox1.Location, textBox1.Size);
           
            c1 = new Rectangle(comboBox1.Location, comboBox1.Size);
            c2 = new Rectangle(comboBox2.Location, comboBox2.Size);
           
            d1 = new Rectangle(dataGridView1.Location, dataGridView1.Size);
            

        }
        private void Form8_Resiz(object sender, EventArgs e)
        {

            resize_Control(button1, b1);
            resize_Control(button2, b2);
            
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
           
            resize_Control(textBox1, t1);
            
            resize_Control(comboBox1, c1);
            resize_Control(comboBox2, c2);
            
            resize_Control(dataGridView1, d1);
           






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

        void BindData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM M;", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }
        void Fillcombo()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            SqlCommand cmd = new SqlCommand("SELECT * FROM M;", con);
            SqlDataReader dr2;
                con.Open();
                dr2 = cmd.ExecuteReader();
                while (dr2.Read())
                {
                    string Day = (dr2["Day"].ToString());

                    comboBox1.Items.Add(Day);
                }
            con.Close();
        }

            private void Form14_Load(object sender, EventArgs e)
        {
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form13 F13 = new Form13();
            F13.Tag = this;
            F13.StartPosition = FormStartPosition.Manual;
            F13.Location = this.Location;
            Form13 form2 = new Form13();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F13.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            if(comboBox2.Text == "Breakfast")
            {
                SqlCommand cmd = new SqlCommand("UPDATE M SET Breakfast = @Menu WHERE Day = @Day", con);
                cmd.Parameters.AddWithValue("@Day", comboBox1.Text);
                cmd.Parameters.AddWithValue("@Menu", textBox1.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated");
                BindData();
            }
            else if (comboBox2.Text == "Lunch")
            {
                SqlCommand cmd = new SqlCommand("UPDATE M SET Lunch = @Menu WHERE Day = @Day", con);
                cmd.Parameters.AddWithValue("@Day", comboBox1.Text);
                cmd.Parameters.AddWithValue("@Menu", textBox1.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated");
                BindData();
            }
            else if(comboBox2.Text == "Dinner")
            {
                SqlCommand cmd = new SqlCommand("UPDATE M SET Dinner = @Menu WHERE Day = @Day", con);
                cmd.Parameters.AddWithValue("@Day", comboBox1.Text);
    
                cmd.Parameters.AddWithValue("@Menu", textBox1.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated");
                BindData();
            }
        }
    }
}
