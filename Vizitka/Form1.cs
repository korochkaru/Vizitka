namespace Vizitka
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string city = textBoxCity.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(city))
            {
                labelGreeting.Text = "Заполните имя и город!";
                labelGreeting.ForeColor = Color.Red;
            }
            else
            {
                labelGreeting.Text = $"Здравствуйте, {name}! Ваш город – {city}.";
                labelGreeting.ForeColor = Color.DarkGreen;
            }
            if (checkBoxHide.Checked)
            {
                labelGreeting.Visible = false;
            }
            else
            {
                labelGreeting.Visible = true;
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Text = "";
            textBoxCity.Text = "";
            labelGreeting.Text = "";
            textBoxName.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxHide_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
