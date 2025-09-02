using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form17 : Form
    {
        private Size formOriginalSize;
        private Rectangle B1;
        private Rectangle B2;
        private Rectangle B3;
        private Rectangle B4;
        private Rectangle B5;
        private Rectangle B6;
        private Rectangle B7;
        private Rectangle B8;
        public Form17()
        {
            InitializeComponent();
            this.Resize += Form1_Resiz;
            formOriginalSize = this.Size;
            B1 = new Rectangle(button1.Location, button1.Size);
            B2 = new Rectangle(button2.Location, button1.Size);
            B3 = new Rectangle(button3.Location, button3.Size);
            B4 = new Rectangle(button4.Location, button4.Size);
            B5 = new Rectangle(button5.Location, button5.Size);
            B6 = new Rectangle(button6.Location, button6.Size);
            B7 = new Rectangle(button7.Location, button7.Size);
            B8 = new Rectangle(button8.Location, button8.Size);
        }
        private void Form1_Resiz(object sender, EventArgs e)
        {
            resize_Control(button1, B1);
            resize_Control(button2, B2);
            resize_Control(button3, B3);
            resize_Control(button4, B4);
            resize_Control(button5, B5);
            resize_Control(button6, B6);
            resize_Control(button7, B7);
            resize_Control(button8, B8);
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
            Form18 form18 = new Form18();
            form18.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form19 form18 = new Form19();
            form18.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form20 form18 = new Form20();
            form18.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form21 form18 = new Form21();
            form18.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form22 form18 = new Form22();
            form18.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form23 form18 = new Form23();
            form18.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form24 form18 = new Form24();
            form18.Show();
        }

        private void button8_Click(object sender, EventArgs e)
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
    }
}
