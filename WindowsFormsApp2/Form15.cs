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
    public partial class Form15 : Form
    {
        private Size formOriginalSize;
        private Rectangle b1;
        private Rectangle d1;
        private Rectangle d2;

        public Form15()
        {
            InitializeComponent();
            this.Resize += Form8_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
           
            d1 = new Rectangle(dataGridView1.Location, dataGridView1.Size);
            d2 = new Rectangle(dataGridView2.Location, dataGridView2.Size);
           

        }
        private void Form8_Resiz(object sender, EventArgs e)
        {

            resize_Control(button1, b1);
           
            resize_Control(dataGridView1, d1);
            resize_Control(dataGridView2, d2);
            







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
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM P3;", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();

            con.Open();
            SqlDataAdapter da3 = new SqlDataAdapter("SELECT * FROM P1;", con);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            dataGridView2.DataSource = dt3;

        }

        private void Form15_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE P3 SET Due = (TotalDue - TotalPay);", con);
            cmd.ExecuteNonQuery();
            con.Close();
            BindData();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form7 form7 = new Form7();
            form7.Tag = this;
            form7.StartPosition = FormStartPosition.Manual;
            form7.Location = this.Location;
            Form7 form2 = new Form7();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            form7.Show();
        }
    }
}
