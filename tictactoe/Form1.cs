using System.Drawing.Text;

namespace tictactoe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool Xturn = true;
        bool Oturn = false;
        int box1 = -1;
        int box2 = -2;
        int box3 = -3;
        int box4 = -4;
        int box5 = -5;
        int box6 = -6;
        int box7 = -7;
        int box8 = -8;
        int box9 = -9;
        private void pictureBox1_Click(object sender, EventArgs e)
        {

            if (Xturn == true)
            {
                pictureBox1.Visible = true;
                pictureBox1.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox1.Enabled = false;
                box1 = 1;
                Titta();

            }
            else if (Oturn == true)
            {
                pictureBox1.Visible = true;
                pictureBox1.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox1.Enabled = false;
                box1 = 0;
                Titta();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox2.Visible = true;
                pictureBox2.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox2.Enabled = false;
                box2 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox2.Visible = true;
                pictureBox2.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox2.Enabled = false;
                box2 = 0;
                Titta();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox3.Visible = true;
                pictureBox3.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox3.Enabled = false;
                box3 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox3.Visible = true;
                pictureBox3.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox3.Enabled = false;
                box3 = 0;
                Titta();
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox6.Visible = true;
                pictureBox6.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox6.Enabled = false;
                box6 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox6.Visible = true;
                pictureBox6.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox6.Enabled = false;
                box6 = 0;
                Titta();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox5.Visible = true;
                pictureBox5.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox5.Enabled = false;
                box5 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox5.Visible = true;
                pictureBox5.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox5.Enabled = false;
                box5 = 0;
                Titta();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox4.Visible = true;
                pictureBox4.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox4.Enabled = false;
                box4 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox4.Visible = true;
                pictureBox4.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox4.Enabled = false;
                box4 = 0;
                Titta();
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox9.Visible = true;
                pictureBox9.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox9.Enabled = false;
                box9 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox9.Visible = true;
                pictureBox9.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox9.Enabled = false;
                box9 = 0;
                Titta();
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox8.Visible = true;
                pictureBox8.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox8.Enabled = false;
                box8 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox8.Visible = true;
                pictureBox8.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox8.Enabled = false;
                box8 = 0;
                Titta();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (Xturn == true)
            {
                pictureBox7.Visible = true;
                pictureBox7.Image = Properties.Resources.X;
                Xturn = false;
                Oturn = true;
                pictureBox7.Enabled = false;
                box7 = 1;
                Titta();
            }
            else if (Oturn == true)
            {
                pictureBox7.Visible = true;
                pictureBox7.Image = Properties.Resources.O;
                Xturn = true;
                Oturn = false;
                pictureBox7.Enabled = false;
                box7 = 0;
                Titta();
            }



        }
        private void Titta()
        {
            if (box1 == box2 && box2 == box3)
            {
                if (box1 == 1)
                { MessageBox.Show("Winner X"); }
                else if (box1 == 0)
                {
                    { MessageBox.Show("Winner O"); }
                }
            }
            if (box4 == box5 && box5 == box6)
            {
                {
                    if (box4 == 1)
                    { MessageBox.Show("Winner X"); }
                    else if (box4 == 0)
                    {
                        { MessageBox.Show("Winner O"); }
                    }
                }
                if (box7 == box8 && box8 == box9)
                {
                    if (box7 == 1)
                    { MessageBox.Show("Winner X"); }
                    else if (box7 == 0)
                    {
                        { MessageBox.Show("Winner O"); }
                    }
                    if (box1 == box4 && box4 == box7)
                    {
                        if (box1 == 1)
                        { MessageBox.Show("Winner X"); }
                        else if (box1 == 0)
                        {
                            { MessageBox.Show("Winner O"); }
                        }
                        if (box2 == box5 && box5 == box8)
                        {
                            if (box2 == 1)
                            { MessageBox.Show("Winner X"); }
                            else if (box2 == 0)
                            {
                                { MessageBox.Show("Winner O"); }
                            }
                            if (box3 == box6 && box6 == box9)
                            {
                                {
                                    if (box3 == 1)
                                    { MessageBox.Show("Winner X"); }
                                    else if (box3 == 0)
                                    {
                                        { MessageBox.Show("Winner O"); }
                                    }
                                    if (box1 == box5 && box5 == box9)
                                    {
                                        {
                                            if (box1 == 1)
                                            { MessageBox.Show("Winner X"); }
                                            else if (box1 == 0)
                                            {
                                                { MessageBox.Show("Winner O"); }
                                            }
                                            if (box3 == box5 && box5 == box7)
                                            {
                                                {
                                                    if (box3 == 1)
                                                    { MessageBox.Show("Winner X"); }
                                                    else if (box3 == 0)
                                                    {
                                                        { MessageBox.Show("Winner O"); }
                                                    }
                                                    if (pictureBox1.Enabled == false && pictureBox2.Enabled == false && pictureBox3.Enabled == false && pictureBox4.Enabled == false && pictureBox5.Enabled == false && pictureBox6.Enabled == false && pictureBox7.Enabled == false && pictureBox8.Enabled == false && pictureBox9.Enabled == false)
                                                    {
                                                        MessageBox.Show("Tie");
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.Empty;
            pictureBox1.Enabled = true;
            box1 = -1;
            pictureBox2.Image = Properties.Resources.Empty;
            pictureBox2.Enabled = true;
            box2 = -2;
            pictureBox3.Image = Properties.Resources.Empty;
            pictureBox3.Enabled = true;
            box3 = -3;
            pictureBox4.Image = Properties.Resources.Empty;
            pictureBox4.Enabled = true;
            box4 = -4;
            pictureBox5.Image = Properties.Resources.Empty;
            pictureBox5.Enabled = true;
            box5 = -5;
            pictureBox6.Image = Properties.Resources.Empty;
            pictureBox6.Enabled = true;
            box6 = -6;
            pictureBox7.Image = Properties.Resources.Empty;
            pictureBox7.Enabled = true;
            box7 = -7;
            pictureBox8.Image = Properties.Resources.Empty;
            pictureBox8.Enabled = true;
            box8 = -8;
            pictureBox9.Image = Properties.Resources.Empty;
            pictureBox9.Enabled = true;
            box9 = -9;

        }
    }
}

