using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form7 : Form
    {
        private Size formOriginalSize;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle b3;
        private Rectangle b4;
        private Rectangle b5;
        private Rectangle b6;
        private Rectangle d1;
        private Rectangle d2;
        private Rectangle c1;
        private Rectangle c2;
        private Rectangle c3;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle l4;
        private Rectangle t1;

        public Form7()
        {
            InitializeComponent();
            Fillcombo();
            BindData();
            this.Resize += Form7_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            b3 = new Rectangle(button3.Location, button3.Size);
            b4 = new Rectangle(button4.Location, button4.Size);
            b5 = new Rectangle(button5.Location, button5.Size);
            b6 = new Rectangle(button6.Location, button6.Size);
            d1 = new Rectangle(dataGridView1.Location, dataGridView1.Size);
            d2 = new Rectangle(dataGridView2.Location, dataGridView2.Size);
            c1 = new Rectangle(comboBox1.Location, comboBox1.Size);
            c2 = new Rectangle(comboBox2.Location, comboBox2.Size);
            c3 = new Rectangle(comboBox3.Location, comboBox3.Size);
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
            l4 = new Rectangle(label4.Location, label4.Size);
            t1 = new Rectangle(textBox1.Location,textBox1.Size);



        }
        private void Form7_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, b1);
            resize_Control(button2, b2);
            resize_Control(button3, b3);
            resize_Control(button4, b4);
            resize_Control(button5, b5);
            resize_Control(button6, b6);
            resize_Control(dataGridView1, d1);
            resize_Control(dataGridView2, d2);
            resize_Control(comboBox1, c1);
            resize_Control(comboBox2, c2);
            resize_Control(comboBox3, c3);
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(label4, l4);
            resize_Control(textBox1, t1);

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

        private void rBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.rBindingSource.EndEdit();

        }


        private void Form7_Load(object sender, EventArgs e)
        {
            
        }
        void BindData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM R;", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();

            con.Open();
            SqlDataAdapter da3 = new SqlDataAdapter("SELECT * FROM N;", con);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            dataGridView2.DataSource = dt3;
        }

        void Fillcombo()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            SqlCommand cmd = new SqlCommand("SELECT * FROM R;", con);
            SqlDataReader dr2;
            try
            {
                con.Open();
                dr2 = cmd.ExecuteReader();
                while (dr2.Read())
                {
                    string RID = (dr2["RID"].ToString());

                    comboBox3.Items.Add(RID);
                }
            }
            catch
            {
                MessageBox.Show("Room");
            }

            con.Close();
            SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            SqlCommand cmd2 = new SqlCommand("SELECT * FROM Room WHERE RID IS NULL ;", con2);
            SqlDataReader dr;
            try
            {
                con2.Open();
                dr = cmd2.ExecuteReader();
                while (dr.Read())
                {
                    string Room = (dr["Room"].ToString());

                    comboBox2.Items.Add(Room);
                }
            }
            catch
            {
                MessageBox.Show("Room");
            }

            con2.Close();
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

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE R SET Status=@Status,Room=@Room WHERE RID = @RID;", con);
            cmd.Parameters.AddWithValue("@RID", comboBox3.Text);
            cmd.Parameters.AddWithValue("@Status", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Room", comboBox2.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            if(comboBox1.Text=="Accepted")
                {
                con.Open();
                SqlCommand cmd2 = new SqlCommand("UPDATE Room SET RID = @RID WHERE  Room = @Room", con);
                cmd2.Parameters.AddWithValue("@RID", comboBox3.Text);
                cmd2.Parameters.AddWithValue("Room", comboBox2.Text);
                cmd2.ExecuteNonQuery();
                con.Close();
                con.Open();
                SqlCommand cmd3 = new SqlCommand("INSERT INTO P3(RID,JoinDate) VALUES(@RID,GetDate())", con);
                cmd3.Parameters.AddWithValue("@RID", comboBox3.Text);
                cmd3.ExecuteNonQuery();
                con.Close();
            }
            else if(comboBox1.Text == "Rejected")
            {
                con.Open();
                SqlCommand cmd3 = new SqlCommand("UPDATE R SET Room = NULL WHERE  RID=@RID", con);
                cmd3.Parameters.AddWithValue("RID", comboBox3.Text);
                cmd3.ExecuteNonQuery();
                con.Close();
                con.Open();
                SqlCommand cmd2 = new SqlCommand("UPDATE Room SET RID = NULL WHERE  RID=@RID", con);
                cmd2.Parameters.AddWithValue("RID", comboBox3.Text);
                cmd2.ExecuteNonQuery();
                con.Close();
            }
            MessageBox.Show("Updated");
            BindData();
            

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            

            
            

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO N(Date,Notice) VALUES(GetDate(),@Notice);", con);
            cmd.Parameters.AddWithValue("@Notice", textBox1.Text);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Notice Added");
            BindData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form11 f11= new Form11();
            f11.Tag = this;
            f11.StartPosition = FormStartPosition.Manual;
            f11.Location = this.Location;
            Form11 form2 = new Form11();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            f11.Show();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form15 form15= new Form15();
            form15.Tag = this;
            form15.StartPosition = FormStartPosition.Manual;
            form15.Location = this.Location;
            Form15 form2 = new Form15();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            form15.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
