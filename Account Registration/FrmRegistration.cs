namespace Account_Registration
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
            textBoxStudentNum.KeyPress += new KeyPressEventHandler(textBoxStudentNum_KeyPress);
            textBoxAge.KeyPress += new KeyPressEventHandler(textBoxAge_KeyPress);
            textBoxContactNum.KeyPress += new KeyPressEventHandler(textBoxContactNum_KeyPress);
            textBoxFirstName.KeyPress += new KeyPressEventHandler(textBoxFirstName_KeyPress);
            textBoxLastName.KeyPress += new KeyPressEventHandler(textBoxLastName_KeyPress);
            textBoxMiddleName.KeyPress += new KeyPressEventHandler(textBoxFirstName_KeyPress);

            comboBoxProgram.Items.AddRange(new object[] {"BS in Information Technology", "BS in Computer Science", "BS in Computer Engineering", "BS in Accountancy", "BS in Hospitality Management", "BS in Culinary Management", "BS in Tourism Management", "Bachelor of Multimedia Arts"});
        }

        private void textBoxStudentNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true; 
        }
        private void textBoxAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;
        }

        private void textBoxContactNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;
        }

        private void textBoxFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ( char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void textBoxLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit((char)e.KeyChar))
                e.Handled = true;
        }

        private void textBoxMiddleName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit((char)e.KeyChar))
                e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) || string.IsNullOrWhiteSpace(textBoxLastName.Text) || string.IsNullOrWhiteSpace(textBoxMiddleName.Text) || string.IsNullOrWhiteSpace(textBoxAddress.Text) || string.IsNullOrWhiteSpace(comboBoxProgram.Text) || string.IsNullOrWhiteSpace(textBoxAge.Text) || string.IsNullOrWhiteSpace(textBoxContactNum.Text) || string.IsNullOrWhiteSpace(textBoxStudentNum.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (!long.TryParse(textBoxAge.Text, out long age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            if (!long.TryParse(textBoxContactNum.Text, out long contactNum) || textBoxContactNum.Text.Length < 10)
            {
                MessageBox.Show("Please enter a valid contact number (at least 10 digits).");
                return;
            }

            if (!long.TryParse(textBoxStudentNum.Text, out long studentNum) || studentNum <= 0)
            {
                MessageBox.Show("Please enter a valid student number.");
                return;
            }

            StudentInfoClass.firstName = textBoxFirstName.Text.ToString();
            StudentInfoClass.lastName = textBoxLastName.Text.ToString();
            StudentInfoClass.middleName = textBoxMiddleName.Text.ToString();
            StudentInfoClass.address = textBoxAddress.Text.ToString();
            StudentInfoClass.program = comboBoxProgram.Text.ToString();
            StudentInfoClass.age = age;
            StudentInfoClass.contactNo = contactNum;
            StudentInfoClass.studentNo = studentNum;

            FrmConfirmation confirmationForm = new FrmConfirmation();
            if(confirmationForm.ShowDialog() == DialogResult.OK)
            {
                textBoxStudentNum.Clear();
                comboBoxProgram.SelectedIndex = -1;
                textBoxFirstName.Clear();
                textBoxLastName.Clear();
                textBoxMiddleName.Clear();
                textBoxAddress.Clear();
                textBoxAge.Clear();
                textBoxContactNum.Clear();
            }
        }
    }
}
