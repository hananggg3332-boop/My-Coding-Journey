using System.Drawing.Text;

namespace calc
{
    public partial class Form1 : Form
    {
        string operation = "";
        double result = 0;
        bool isoperation = false;
        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            button16_Click(sender, e, result);
        }

        private void button16_Click(object sender, EventArgs e, double result)
        {
            Button butt = (Button)sender;
            if (textBox1.Text == "0" || isoperation == true) { textBox1.Clear(); }
            if (butt.Text == ".")
            {
                if (!textBox1.Text.Contains(".")) { textBox1.Text = textBox1.Text + butt.Text; }
            }

            else { textBox1.Text = textBox1.Text + butt.Text; }
            isoperation = false;
        }


        private void button10_Click(object sender, EventArgs e)
        {
            Button but = (Button)sender;
            operation = but.Text;
            result = double.Parse(textBox1.Text);
            isoperation = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            switch (operation)
            {
                case "+":
                    textBox1.Text = (result + double.Parse(textBox1.Text)).ToString();
                    break;


                case "*":
                    textBox1.Text = (result * double.Parse(textBox1.Text)).ToString();
                    break;



                case "/":
                    textBox1.Text = (result / double.Parse(textBox1.Text)).ToString();
                    break;



                case "-":
                    textBox1.Text = (result - double.Parse(textBox1.Text)).ToString();
                    break;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
        }
    }


}

            

        
         

    
