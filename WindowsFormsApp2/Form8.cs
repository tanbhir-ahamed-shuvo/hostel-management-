using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp2
{
    public partial class Form8 : Form
    {
        private Size formOriginalSize;
        public static string O;
        public static string K;
        public static string P;
        public static string N;
        public static string Pay;
        public static string Month;
        private Rectangle b1;
        private Rectangle b2;
        private Rectangle b3;
        private Rectangle b4;
        private Rectangle b5;
        private Rectangle b6;
        private Rectangle b7;
        private Rectangle b8;
        private Rectangle b9;
        private Rectangle b10;
        private Rectangle b11;
        private Rectangle l1;
        private Rectangle l2;
        private Rectangle l3;
        private Rectangle l4;
        private Rectangle l5;
        private Rectangle l6;
        private Rectangle l7;
        private Rectangle l8;
        private Rectangle l9;
        private Rectangle l10;
        private Rectangle l11;
        private Rectangle l12;
        private Rectangle l13;
        private Rectangle l14;
        private Rectangle l15;
        private Rectangle l16;
        private Rectangle l17;
        private Rectangle l18;
        private Rectangle t1;
        private Rectangle t2;
        private Rectangle c1;
        private Rectangle p1;
        private Rectangle d1;
        private Rectangle dd1;
        private Rectangle dd2;
        private Rectangle d2;
        private Rectangle tab1;
        public static int TotalDue;
        public Form8()
        {
            InitializeComponent();
            BindData();
            Fillcombo();
            this.Resize += Form8_Resiz;
            formOriginalSize = this.Size;
            b1 = new Rectangle(button1.Location, button1.Size);
            b2 = new Rectangle(button2.Location, button2.Size);
            b3 = new Rectangle(button3.Location, button3.Size);
            b4 = new Rectangle(button4.Location, button4.Size);
            b5 = new Rectangle(button5.Location, button5.Size);
            b6 = new Rectangle(button6.Location, button6.Size);
            b7 = new Rectangle(button7.Location, button7.Size);
            b8 = new Rectangle(button8.Location, button8.Size);
            b9 = new Rectangle(button9.Location, button9.Size);
            b10 = new Rectangle(button10.Location, button10.Size);
            b11 = new Rectangle(button11.Location, button11.Size);
            l1 = new Rectangle(label1.Location, label1.Size);
            l2 = new Rectangle(label2.Location, label2.Size);
            l3 = new Rectangle(label3.Location, label3.Size);
            l4 = new Rectangle(label4.Location, label4.Size);
            l5 = new Rectangle(label5.Location, label5.Size);
            l6 = new Rectangle(label6.Location, label6.Size);
            l7 = new Rectangle(label7.Location, label7.Size);
            l8 = new Rectangle(label8.Location, label8.Size);
            l9 = new Rectangle(label9.Location, label9.Size);
            l10 = new Rectangle(label10.Location, label10.Size);
            l11 = new Rectangle(label11.Location, label11.Size);
            l12 = new Rectangle(label12.Location, label12.Size);
            l13 = new Rectangle(label13.Location, label13.Size);
            l14 = new Rectangle(label14.Location, label14.Size);
            l15 = new Rectangle(label15.Location, label15.Size);
            l16 = new Rectangle(label16.Location, label16.Size);
            l17 = new Rectangle(label17.Location, label17.Size);
            l18 = new Rectangle(label18.Location, label18.Size);
            t1  = new Rectangle(textBox1.Location, textBox1.Size);
            t2  = new Rectangle(textBox2.Location, textBox2.Size);
            c1  = new Rectangle(comboBox1 .Location,comboBox1.Size);
            p1  = new Rectangle(pictureBox1.Location,pictureBox1.Size);
            d1  = new Rectangle(dataGridView1.Location, dataGridView1.Size);
            d2  = new Rectangle(dataGridView2.Location, dataGridView2.Size);
           tab1 = new Rectangle(tabControl1.Location,tabControl1.Size);
            dd1 = new Rectangle(dateTimePicker1.Location,dateTimePicker1.Size);
            dd2 = new Rectangle(dateTimePicker2.Location,dateTimePicker2.Size);



        }
        private void Form8_Resiz(object sender, EventArgs e)
        {

            resize_Control(button1, b1);
            resize_Control(button2, b2);
            resize_Control(button3, b3);
            resize_Control(button4, b4);
            resize_Control(button5, b5);
            resize_Control(button6, b6);
            resize_Control(button7, b7);
            resize_Control(button8, b8);
            resize_Control(button9, b9);
            resize_Control(button10, b10);
            resize_Control(button11, b11);
            resize_Control(label1, l1);
            resize_Control(label2, l2);
            resize_Control(label3, l3);
            resize_Control(label4, l4);
            resize_Control(label5, l5);
            resize_Control(label6, l6);
            resize_Control(label7, l7);
            resize_Control(label8, l8);
            resize_Control(label9, l9);
            resize_Control(label10, l10);
            resize_Control(label11, l11);
            resize_Control(label12, l12);
            resize_Control(label13, l13);
            resize_Control(label14, l14);
            resize_Control(label15, l15);
            resize_Control(label16, l16);
            resize_Control(label17, l17);
            resize_Control(label18, l18);
            resize_Control(textBox1,t1);
            resize_Control(textBox2, t2);
            resize_Control(comboBox1, c1);
            resize_Control(pictureBox1, p1);
            resize_Control(dataGridView1, d1);
            resize_Control(dataGridView2, d2);
            resize_Control(tabControl1, tab1);
            
            resize_Control(dateTimePicker1, dd1);
            resize_Control(dateTimePicker2, dd2);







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

        void Fillcombo()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            SqlCommand cmd = new SqlCommand("SELECT DATENAME(MONTH, DATEADD(MONTH, 0, GETDATE())) AS MONTH1 , DATENAME(MONTH, DATEADD(MONTH, 1, GETDATE())) AS MONTH2 ,DATENAME(MONTH, DATEADD(MONTH, 2, GETDATE())) AS MONTH3;", con);
            SqlDataReader dr2;
           
            con.Open();
            dr2 = cmd.ExecuteReader();
            dr2.Read();
                
            string MONTH1 = (dr2["MONTH1"].ToString());
            string MONTH2 = (dr2["MONTH2"].ToString());
            string MONTH3 = (dr2["MONTH3"].ToString());

            comboBox1.Items.Add(MONTH1);
            comboBox1.Items.Add(MONTH2);
            comboBox1.Items.Add(MONTH3);

           
        }


        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
    
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form8_Load(object sender, EventArgs e)
        {

   
            SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con2.Open();
            SqlCommand cmd2 = new SqlCommand("SELECT Email FROM login WHERE Username = @Username;", con2);
            cmd2.Parameters.AddWithValue("@Username", Form2.un);
            cmd2.ExecuteNonQuery();
            SqlDataReader Q = cmd2.ExecuteReader();
            Q.Read();
            string X = (Q["Email"].ToString());
            SqlConnection con3 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con3.Open();
            SqlCommand cmd3 = new SqlCommand("SELECT * FROM R WHERE Email = @Email;", con3);
            cmd3.Parameters.AddWithValue("@Email", X);
            cmd3.ExecuteNonQuery();
            SqlDataReader q = cmd3.ExecuteReader();
            q.Read();

            string B = (q["Image"].ToString());
             N = (q["Name"].ToString());
            string E = (q["Email"].ToString());
             P = (q["Phone"].ToString());
            K = (q["Room"].ToString());
            O = (q["RID"].ToString());
            label5.Text = "RID = " + O;
           

            label1.Text = "Name         = " + N;
            label2.Text = "Email          = " + E;
            label3.Text = "Phone No. = " + P;
            label4.Text = "Room No.  = " + K;
            byte[] b = new byte[0];
            b = (Byte[])(q["Image"]);
            MemoryStream ms = new MemoryStream(b);
            pictureBox1.Image = Image.FromStream(ms);
            con3.Close();
            try
            {
                SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                conn.Open();
                SqlCommand cmdd = new SqlCommand("SELECT * FROM L WHERE LID = (SELECT MAX(LID) FROM L WHERE RID = @RID);", conn);
                cmdd.Parameters.AddWithValue("@RID", Form8.O);
                cmdd.ExecuteNonQuery();
                SqlDataReader PP = cmdd.ExecuteReader();
                PP.Read();
                DateTime ED = (DateTime)PP["EndDate"];
                dateTimePicker1.MinDate = ED.AddDays(1);
                dateTimePicker2.MinDate = ED.AddDays(1);
            }
            catch
            {
                dateTimePicker1.MinDate = DateTime.Today.AddDays(1);
                dateTimePicker2.MinDate = DateTime.Today.AddDays(1);
            }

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

        private void label4_Click(object sender, EventArgs e)
        {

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

        private void label5_Click(object sender, EventArgs e)
        {

        }
        void BindData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT CID,RID,Complaint,Complaint_Date,EID,Status FROM C;", con);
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

        private void button4_Click_2(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO C(RID,Room,Complaint,Complaint_Date) VALUES(@RID,@Room,@Complaint,GetDate());", con);
            cmd.Parameters.AddWithValue("@RID", Form8.O);
            cmd.Parameters.AddWithValue("@Room", Form8.K);
            cmd.Parameters.AddWithValue("@Complaint", textBox1.Text);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Complaint Added");
            BindData();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form10 f10 = new Form10();
            f10.Tag = this;
            f10.StartPosition = FormStartPosition.Manual;
            f10.Location = this.Location;

            Form10 form2 = new Form10();

            if (this.WindowState == FormWindowState.Maximized)
            {
                form2.WindowState = FormWindowState.Maximized;
            }

            this.Hide();
            form2.ShowDialog();
            f10.Show();
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con2.Open();
            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) AS COUNT FROM L WHERE Status = 'Pending' AND RID = @RID", con2);
            cmd2.Parameters.AddWithValue("@RID", Form8.O);
            cmd2.ExecuteNonQuery();
            SqlDataReader P = cmd2.ExecuteReader();
            P.Read();
            string A = (P["COUNT"].ToString());
            int Count = int.Parse(A);
            if(Count == 0 )
            {
                con2.Close();
                con2.Open();
                SqlCommand cmd3 = new SqlCommand("INSERT INTO L (RID,Reason,StartDate,EndDate) VALUES(@RID,@Reason,@StartDate,@EndDate)", con2);
                cmd3.Parameters.AddWithValue("@RID", Form8.O);
                cmd3.Parameters.AddWithValue("@Reason", textBox2.Text);
                cmd3.Parameters.AddWithValue("@StartDate", dateTimePicker1.Text);
                cmd3.Parameters.AddWithValue("@EndDate", dateTimePicker2.Text);


                cmd3.ExecuteNonQuery();
                con2.Close();
                MessageBox.Show("Request sent");

            }
            else
            {
                MessageBox.Show("You have one pending request,Please wait for the response");
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con2.Open();
                SqlCommand cmd2 = new SqlCommand("SELECT * FROM L WHERE LID = (SELECT MAX(LID) FROM L WHERE RID = @RID);", con2);
                cmd2.Parameters.AddWithValue("@RID", Form8.O);
                cmd2.ExecuteNonQuery();
                SqlDataReader P = cmd2.ExecuteReader();
                P.Read();
                string S = (P["Status"].ToString());
                DateTime SD = (DateTime)P["StartDate"];
                DateTime ED = (DateTime)P["EndDate"];
                string FSD = SD.ToString("dd MMMM yyyy");
                string FED = ED.ToString("dd MMMM yyyy");      

                MessageBox.Show("Your Leave Application For " + FSD + " to " + FED + " is " + S);

            }
            catch
            {
                MessageBox.Show("You have no Application");
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            Form12 F12 = new Form12();
            F12.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            PayAmount();
            Month = comboBox1.Text;
            Pay = button11.Text;
            Form16 F16 = new Form16();
            F16.Show();
        }
        void PayAmount()
        {
            try
            {
                Dictionary<string, int> monthMap = new Dictionary<string, int>
            {
                {"January", 1},
                {"February", 2},
                {"March", 3},
                {"April", 4},
                {"May", 5},
                {"June", 6},
                {"July", 7},
                {"August", 8},
                {"September", 9},
                {"October", 10},
                {"November", 11},
                {"December", 12}
             };
                string MMM = comboBox1.Text;
                int MN = monthMap[MMM] + 1;

                SqlConnection con2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
                con2.Open();
                SqlCommand cmd2 = new SqlCommand("SELECT ((DATEDIFF(MONTH,JoinDate ,@MONTH))*1500) +(DATEDIFF(DAY,JoinDate ,@MONTH)*170)-TotalPay AS TD FROM P3 WHERE RID =@RID;", con2);
                cmd2.Parameters.AddWithValue("@RID", Form8.O);
                cmd2.Parameters.AddWithValue("@MONTH", new DateTime(2023, MN, 1));
                cmd2.ExecuteNonQuery();
                SqlDataReader P = cmd2.ExecuteReader();
                P.Read();
                string TD1 = (P["TD"].ToString());
                int TD = int.Parse(TD1);
                con2.Close();
                con2.Open();
                SqlCommand cmd3 = new SqlCommand("SELECT ISNULL((SUM(DATEDIFF(DAY,StartDate,EndDate))+1)*170,0) AS TLDP FROM L WHERE RID = @RID AND Status = 'Accepted' AND StartDate <= @MONTH AND EndDate <= @MONTH;", con2);
                cmd3.Parameters.AddWithValue("@RID", Form8.O);
                cmd3.Parameters.AddWithValue("@MONTH", new DateTime(2023, MN, 1));
                cmd3.ExecuteNonQuery();
                SqlDataReader Q = cmd3.ExecuteReader();
                Q.Read();
                string TLDP1 = (Q["TLDP"].ToString());
                int TLDP = int.Parse(TLDP1);
                con2.Close();
                TotalDue = TD - TLDP;
            }
            catch
            {
                MessageBox.Show("Select a Month");
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            PayAmount();
            Month = comboBox1.Text;
            Pay = button8.Text;
            Form16 F16 = new Form16();
            F16.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            PayAmount();
            Month = comboBox1.Text;
            Pay = button9.Text;
            Form16 F16 = new Form16();
            F16.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            PayAmount();
            Month = comboBox1.Text;
            Pay = button10.Text;
            Form16 F16 = new Form16();
            F16.Show();
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
