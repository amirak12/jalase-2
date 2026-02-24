using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApplication3
{
    public partial class home : Form
    {
        int sec = 0;
        int min = 0;
        public home()
        {
            InitializeComponent();
            box.Items.Add("russan");
            box.Items.Add("hezballah");
            box.Items.Add("Empire OF Pahlavi");
            box.Items.Add("pastaran security");
            selectbox.Items.Add("russan");
            selectbox.Items.Add("hezballah");
            selectbox.Items.Add("Empire OF Pahlavi");
           
            selectbox.Items.Add("pastaran security");


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label4.Left += 10;
            sec += 1;
            if (sec == 60)
            {
                sec = 0;
                min += 1;

            }
            secend.Text = sec.ToString();
            minute.Text = min.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void START_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void STOP_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }

        private void FAST_Click(object sender, EventArgs e)
        {
            timer1.Interval -= 10;
        }

        private void SLOW_Click(object sender, EventArgs e)
        {
            timer1.Interval += 10;

        }

        private void EXIT_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                if (checkBox1.Checked) 
                {
                    secend.ForeColor = System.Drawing.Color.Pink;
                    minute.ForeColor = System.Drawing.Color.Pink;
                }
                if (checkBox2.Checked) 
                {
                    label4.ForeColor = System.Drawing.Color.Pink;
                }
            }

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                if (checkBox1.Checked)
                {
                    secend.ForeColor = System.Drawing.Color.Purple;
                    minute.ForeColor = System.Drawing.Color.Purple;
                }
                if (checkBox2.Checked)
                {
                    label4.ForeColor = System.Drawing.Color.Purple;
                }
            }

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                if (checkBox1.Checked)
                {
                    secend.ForeColor = System.Drawing.Color.Blue;
                    minute.ForeColor = System.Drawing.Color.Blue;
                }
                if (checkBox2.Checked)
                {
                    label4.ForeColor = System.Drawing.Color.Blue;
                }
            }

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                if (checkBox1.Checked)
                {
                    secend.ForeColor = System.Drawing.Color.Red;
                    minute.ForeColor = System.Drawing.Color.Red;
                }
                if (checkBox2.Checked)
                {
                    label4.ForeColor = System.Drawing.Color.Red;
                }
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void resetstyle_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            checkBox2.Checked = false;
            checkBox1.Checked = false;

            minute.ForeColor = System.Drawing.Color.Black;
            secend.ForeColor = System.Drawing.Color.Black;
            label4.ForeColor = System.Drawing.Color.Black;
            minute.Font = new Font(FontFamily.GenericSansSerif, 24);
            secend.Font = new Font(FontFamily.GenericSansSerif, 24);
            label4.Font = new Font(FontFamily.GenericSansSerif, 24);
            
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked) 
            {
                if (checkBox1.Checked) 
                {
                    minute.Font = new Font(FontFamily.GenericMonospace, 14);
                    secend.Font = new Font(FontFamily.GenericMonospace, 14);
                }
                if (checkBox2.Checked) 
                {
                    // you can also do that label4.Font = new Font(label4.Font.FontFamily,14)
                    label4.Font = new Font(FontFamily.GenericMonospace, 14);
                }
            }
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                if (checkBox1.Checked)
                {
                    minute.Font = new Font(FontFamily.GenericMonospace, 15);
                    secend.Font = new Font(FontFamily.GenericMonospace, 15);
                }
                if (checkBox2.Checked)
                {
                    // you can also do that label4.Font = new Font(label4.Font.FontFamily,14)
                    label4.Font = new Font(FontFamily.GenericMonospace, 15);
                }
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked)
            {
                if (checkBox1.Checked)
                {
                    minute.Font = new Font(FontFamily.GenericMonospace, 18);
                    secend.Font = new Font(FontFamily.GenericMonospace, 18);
                }
                if (checkBox2.Checked)
                {
                    // you can also do that label4.Font = new Font(label4.Font.FontFamily,14)
                    label4.Font = new Font(FontFamily.GenericMonospace, 18);
                }
            }
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton8.Checked)
            {
                if (checkBox1.Checked)
                {
                    minute.Font = new Font(FontFamily.GenericMonospace, 20);
                    secend.Font = new Font(FontFamily.GenericMonospace, 20);
                }
                if (checkBox2.Checked)
                {
                    // you can also do that label4.Font = new Font(label4.Font.FontFamily,14)
                    label4.Font = new Font(FontFamily.GenericMonospace, 20);
                    
                }
            }
        }
        

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectbox.SelectedItem == "russan")
            {
                label4.Text = "russan";

            }
            if (selectbox.SelectedItem == "hezballah") 
            {
                label4.Text = "hezballah";
            }
            if (selectbox.SelectedItem == "Empire OF Pahlavi")
            
            {
                label4.Text = "Empire OF Pahlavi";
            }
            if (selectbox.SelectedItem == "pastaran security") 
            {
                label4.Text = "pastaran security";

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (box.SelectedItem == "russan")
            {
                label4.Text = "russan";

            }
            if (box.SelectedItem == "hezballah")
            {
                label4.Text = "hezballah";
            }
            if (box.SelectedItem == "Empire OF Pahlavi")
            {
                label4.Text = "Empire OF Pahlavi";
            }
            if (box.SelectedItem == "pastaran security")
            {
                label4.Text = "pastaran security";
            }

        }
    }
}
