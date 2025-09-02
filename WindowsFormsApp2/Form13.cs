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
    public partial class Form13 : Form
    {
        private Size formOriginalSize;
        private Rectangle l10;
        private Rectangle l11;
        private Rectangle l12;
        private Rectangle l13;
        private Rectangle l14;
        private Rectangle l15;
        private Rectangle l16;
        private Rectangle l17;
        private Rectangle l18;
        private Rectangle l1;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle b7;
        public Form13()
        {
            InitializeComponent();
            this.Resize += Form8_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            
            b7 = new Rectangle(button7.Location, button7.Size);
            
            l1 = new Rectangle(label1.Location, label1.Size);
           
            l10 = new Rectangle(label10.Location, label10.Size);
            l11 = new Rectangle(label11.Location, label11.Size);
            l12 = new Rectangle(label12.Location, label12.Size);
            l13 = new Rectangle(label13.Location, label13.Size);
            l14 = new Rectangle(label14.Location, label14.Size);
            l15 = new Rectangle(label15.Location, label15.Size);
            l16 = new Rectangle(label16.Location, label16.Size);
           



        }
        private void Form8_Resiz(object sender, EventArgs e)
        {

            resize_Control(button1, b1);
            resize_Control(button2, b2);
            
            resize_Control(button7, b7);
           
            
           
            resize_Control(label1, l1);
            
            resize_Control(label10, l10);
            resize_Control(label11, l11);
            resize_Control(label12, l12);
            resize_Control(label13, l13);
            resize_Control(label14, l14);
            resize_Control(label15, l15);
            resize_Control(label16, l16);
           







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

        private void Form13_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT (SELECT COUNT (RID) FROM R WHERE Status='Accepted' )-(SELECT COUNT (RID) FROM L WHERE GETDATE()>=StartDate AND GETDATE()<=EndDate ) as COUNT ;", con);
            cmd.ExecuteNonQuery();
            SqlDataReader P = cmd.ExecuteReader();
            P.Read();
            string T = (P["COUNT"].ToString());
            int A = int.Parse(T);
            label1.Text = ("Total present student = " + A);
            SqlConnection con5 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con5.Open();
            SqlCommand cmd5 = new SqlCommand("SELECT * FROM M Where Day = DATENAME(WEEKDAY, GETDATE());;", con5);

            cmd5.ExecuteNonQuery();
            SqlDataReader P5 = cmd5.ExecuteReader();
            P5.Read();
            string DD = (P5["Day"].ToString());
            string BF = (P5["Breakfast"].ToString());
            string L = (P5["Lunch"].ToString());
            string D = (P5["Dinner"].ToString());
            label10.Text = ("Todey's Menu(" + DD + ")");
            label16.Text = BF;
            label15.Text = L;
            label14.Text = D;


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
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form14 F14 = new Form14();
            F14.Tag = this;
            F14.StartPosition = FormStartPosition.Manual;
            F14.Location = this.Location;
            Form14 form2 = new Form14();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            F14.Show();
        }
    }
}
