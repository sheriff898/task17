using System;
using System.Drawing;
using System.Windows.Forms;

namespace task17
{
    public partial class Form1 : Form
    {
        private string aktivOyuncu = "X";
        private int addimSayi = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void OyunDüyməsi_Click(object sender, EventArgs e)
        {
            Button secilenXana = sender as Button;

            if (secilenXana == null || !string.IsNullOrEmpty(secilenXana.Text))
                return;

            secilenXana.Text = aktivOyuncu;
            addimSayi++;
            aktivOyuncu = (aktivOyuncu == "X") ? "O" : "X";
            label2.Text = aktivOyuncu;

            NeticeniYoxla();
        }

        private void NeticeniYoxla()
        {
            Button[,] udusXettleri =
            {
                { button1, button2, button3 },
                { button4, button5, button6 },
                { button7, button8, button9 },
                { button1, button4, button7 },
                { button2, button5, button8 },
                { button3, button6, button9 },
                { button1, button5, button9 },
                { button3, button5, button7 }
            };

            for (int setir = 0; setir < udusXettleri.GetLength(0); setir++)
            {
                Button birinci = udusXettleri[setir, 0];
                Button ikinci = udusXettleri[setir, 1];
                Button ucuncu = udusXettleri[setir, 2];

                if (!string.IsNullOrEmpty(birinci.Text) &&
                    birinci.Text == ikinci.Text &&
                    ikinci.Text == ucuncu.Text)
                {
                    XanalariRengle(birinci, ikinci, ucuncu);
                    MessageBox.Show($"{birinci.Text} qalib");
                    XanalariDeaktivEt();
                    return;
                }
            }

            if (addimSayi == 9)
            {
                MessageBox.Show("Heç-heçə!");
            }
        }

        private void XanalariRengle(Button a, Button b, Button c)
        {
            a.BackColor = Color.Cyan;
            b.BackColor = Color.Cyan;
            c.BackColor = Color.Cyan;
        }

        private void XanalariDeaktivEt()
        {
            foreach (Button xana in ButunXanalariGetir())
            {
                xana.Enabled = false;
            }
        }

        private Button[] ButunXanalariGetir()
        {
            return new Button[]
            {
                button1, button2, button3,
                button4, button5, button6,
                button7, button8, button9
            };
        }

        private void button10_Click(object sender, EventArgs e)
        {
            aktivOyuncu = "X";
            addimSayi = 0;
            label2.Text = aktivOyuncu;

            foreach (Button xana in ButunXanalariGetir())
            {
                xana.Enabled = true;
                xana.Text = string.Empty;
                xana.BackColor = Color.White;
            }
        }
    }
}