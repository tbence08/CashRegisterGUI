namespace CashRegisterGUI
{
    public partial class FrmCashRegister : Form
    {
        public FrmCashRegister()
        {
            textBox1.Click += TextBox1_Click;
            numericUpDown1.Click += NumericUpDown1_Click;
            button1.Click += Button1_Click;
            listBox1.Click += ListBox1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
        }


        private void Button3_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ListBox1_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("A termék neve nem lehet üres!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                listBox1.Items.Add(textBox1.Text + " – " + numericUpDown1.Value + " Ft");
                textBox1.Text = "";
                textBox1.Focus();
            }
        }

        private void NumericUpDown1_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void TextBox1_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}