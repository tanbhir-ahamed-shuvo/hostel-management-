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
    public partial class Form9 : Form
    {
        private Size formOriginalSize;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle c1;
        private Rectangle c2;
        private Rectangle c3;
        public Form9()
        {
            InitializeComponent();
            this.Resize += Form9_Resiz;
            formOriginalSize = this.Size;
            Fillcombo();
            BindData();
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location ,label2.Size);
            l3 = new Rectangle(label3.Location ,label3.Size);
            c1 = new Rectangle(comboBox1.Location, comboBox1.Size);
            c2 = new Rectangle(comboBox2.Location,comboBox2.Size);
            c3 = new Rectangle(dataGridView1.Location,dataGridView1.Size);

        }
        private void Form9_Resiz(object sender, EventArgs e)
        {
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(comboBox1, c1);
            resize_Control(comboBox2, c2);
            resize_Control(button1, b1);
            resize_Control(button2, b2);
            resize_Control(dataGridView1 , c3);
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
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM C ;", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        void Fillcombo()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            SqlCommand cmd = new SqlCommand("SELECT CID FROM C WHERE Status = 'Pending' OR Status = 'Working';", con);
            SqlDataReader dr2;
            try
            {
                con.Open();
                dr2 = cmd.ExecuteReader();
                while (dr2.Read())
                {
                    string CID = (dr2["CID"].ToString());

                    comboBox1.Items.Add(CID);
                }
            }
            catch
            {
                MessageBox.Show("Room");
            }

            con.Close();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            label1.Text = ("EID = " + Form2.un);

        }

        private void loginBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE C SET Status=@Status, EID= @EID WHERE CID = @CID;", con);
            cmd.Parameters.AddWithValue("@CID", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Status", comboBox2.Text);
            cmd.Parameters.AddWithValue("EID", Form2.un);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            BindData();
            con.Close();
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
