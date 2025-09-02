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

namespace WindowsFormsApp2
{
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
        }

        private void lBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.lBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }
        void BindData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= C:\Users\ASUS\Downloads\WindowsFormsApp2 (5)\WindowsFormsApp2\WindowsFormsApp2\Database1.mdf;Integrated Security=True;Connect Timeout = 30");
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM L;", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            lDataGridView.DataSource = dt;
            con.Close();
        }

        private void Form24_Load(object sender, EventArgs e)
        {
          BindData();

        }
    }
}
