using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace X_and_o
{
    public partial class Form1 : Form
    {
        bool play = true;



        public Form1()
        {
            InitializeComponent();
        }

        private void firest_paint(object sender, PaintEventArgs e)
        {
            Color whit = Color.FromArgb(255, 0, 0, 0);
            Pen whitpen = new Pen(whit);
            whitpen.Width = 20;

            whitpen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            whitpen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(whitpen, 100, 200, 400,200);
           e.Graphics.DrawLine(whitpen,100,300,400,300);

            e.Graphics.DrawLine(whitpen, 200, 100, 200, 400);
            e.Graphics.DrawLine(whitpen, 300, 100, 300, 400);

        }

        void winner()
        {
            switch (play)
            {
                case true:
                    {
                        MessageBox.Show("the winner play(2) O ");
                        this.Close();
                        break;
                    }
                case false:
                    {
                        MessageBox.Show("the winner play(1) X ");
                        this.Close();
                        break;
                    }
            }

        }




        public bool endreselt(Button btn1, Button btn2, Button btn3)
        {
            if(btn1.Tag.ToString()!="?"&& btn1.Tag.ToString()== btn2.Tag.ToString()&& btn1.Tag.ToString()== btn3.Tag.ToString())
            {
           
                    winner();
                    return true;  
            }
            return false;
        }



   


        public void chakwinner()
        {
            if (endreselt(bt1, bt2, bt3)) return;
            if (endreselt(bt4, bt5, bt6)) return;
            if (endreselt(bt7, bt8, bt9)) return;
            if (endreselt(bt1, bt4, bt7)) return;
            if (endreselt(bt2, bt5, bt8)) return;
            if (endreselt(bt3, bt6, bt9)) return;
            if (endreselt(bt1, bt5, bt9)) return;
            if (endreselt(bt3, bt5, bt7)) return;

        }

        void chang_char(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (play)
                {
                    case true:
                        {
                            label1.Text = "play2";
                            btn.Text = "x";
                            btn.Tag = "x";
                            play = false;
                            btn.BackColor = Color.Blue;
                            chakwinner();
                            break;
                        }
                    case false:
                        {
                            label1.Text = "play1";
                            btn.Text = "o";
                            btn.Tag = "o";
                            play = true;
                            btn.BackColor = Color.Yellow;
                            chakwinner();
                            break;
                        }


                }

            }
        }
       




        private void bt2_Click(object sender, EventArgs e)
        {
            chang_char(bt2);
        }

        private void bt3_Click(object sender, EventArgs e)
        {
            chang_char(bt3);
        }

        private void bt4_Click(object sender, EventArgs e)
        {
            chang_char(bt4);
        }

        private void bt5_Click(object sender, EventArgs e)
        {
            chang_char(bt5);
        }

        private void bt6_Click(object sender, EventArgs e)
        {
            chang_char(bt6);
        }

        private void bt7_Click(object sender, EventArgs e)
        {
            chang_char(bt7);
        }

        private void bt8_Click(object sender, EventArgs e)
        {
            chang_char(bt8);
        }

        private void bt9_Click(object sender, EventArgs e)
        {
            chang_char(bt9);
        }

        private void bt1_Click_1(object sender, EventArgs e)
        {
            chang_char(bt1);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
