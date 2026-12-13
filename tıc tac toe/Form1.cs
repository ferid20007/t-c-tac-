using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToeOyunu
{
    public partial class Form1 : Form
    {
        bool novbeX = true;
        int gedisSayi = 0;

        public Form1()
        {
            InitializeComponent();
            OyunBaslat();
        }

        private void OyunBaslat()
        {
            Button[] xanalar = { button1, button2, button3, button4, button5, button6, button7, button8, button9 };

            foreach (Button btn in xanalar)
            {
                btn.Text = "";
                btn.BackColor = Color.White;
                btn.Enabled = true;
                btn.Click -= Xana_Click;
                btn.Click += Xana_Click;
            }

            novbeX = true;
            gedisSayi = 0;
            lblNovbe.Text = "X";

            btnYeniOyun.Click -= BtnYeniOyun_Click;
            btnYeniOyun.Click += BtnYeniOyun_Click;
        }

        private void Xana_Click(object sender, EventArgs e)
        {
            Button kliklenenXana = (Button)sender;

            if (kliklenenXana.Text != "")
                return;

            if (novbeX)
            {
                kliklenenXana.Text = "X";
                lblNovbe.Text = "O";
            }
            else
            {
                kliklenenXana.Text = "O";
                lblNovbe.Text = "X";
            }

            novbeX = !novbeX;
            gedisSayi++;

            QalibiYoxla();
        }

        private void QalibiYoxla()
        {
            bool qalibVar = false;

            if (UcluYoxla(button1, button2, button3)) qalibVar = true;
            else if (UcluYoxla(button4, button5, button6)) qalibVar = true;
            else if (UcluYoxla(button7, button8, button9)) qalibVar = true;
            else if (UcluYoxla(button1, button4, button7)) qalibVar = true;
            else if (UcluYoxla(button2, button5, button8)) qalibVar = true;
            else if (UcluYoxla(button3, button6, button9)) qalibVar = true;
            else if (UcluYoxla(button1, button5, button9)) qalibVar = true;
            else if (UcluYoxla(button3, button5, button7)) qalibVar = true;

            if (qalibVar)
            {
                string qalib = novbeX ? "O" : "X";
                MessageBox.Show(qalib + " qalib");
                XanalariKilidle();
            }
            else if (gedisSayi == 9)
            {
                MessageBox.Show("Boş xana qalmadı! Oyun heç-heçə bitdi.");
            }
        }

        private bool UcluYoxla(Button b1, Button b2, Button b3)
        {
            if (b1.Text != "" && b1.Text == b2.Text && b2.Text == b3.Text)
            {
                b1.BackColor = Color.Cyan;
                b2.BackColor = Color.Cyan;
                b3.BackColor = Color.Cyan;
                return true;
            }
            return false;
        }

        private void XanalariKilidle()
        {
            Button[] xanalar = { button1, button2, button3, button4, button5, button6, button7, button8, button9 };
            foreach (Button btn in xanalar)
            {
                btn.Enabled = false;
            }
        }

        private void BtnYeniOyun_Click(object sender, EventArgs e)
        {
            OyunBaslat();
        }
    }
}