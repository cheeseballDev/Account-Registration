using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Account_Registration
{
    public partial class FrmConfirmation : Form
    {
        private DelegateText delegateProgram, delegateLastName, delegateFirstName, delegateMiddleName, delegateAddress;
        private DelegateNumber delegateAge, delegateContactNum, delegateStudentNum;
        public FrmConfirmation()
        {
            InitializeComponent();
            delegateProgram = new DelegateText(StudentInfoClass.getProgram);
            delegateLastName = new DelegateText(StudentInfoClass.getLastName);
            delegateFirstName = new DelegateText(StudentInfoClass.getFirstName);
            delegateMiddleName = new DelegateText(StudentInfoClass.getMiddleName);
            delegateAddress = new DelegateText(StudentInfoClass.getAddress);
            delegateAge = new DelegateNumber(StudentInfoClass.getAge);
            delegateContactNum = new DelegateNumber(StudentInfoClass.getContactNo);
            delegateStudentNum = new DelegateNumber(StudentInfoClass.getStudentNo);

            labelProgram.Text = delegateProgram(StudentInfoClass.program);
            labelFirstName.Text = delegateFirstName(StudentInfoClass.firstName);
            labelLastName.Text = delegateLastName(StudentInfoClass.lastName);
            labelMiddleName.Text = delegateMiddleName(StudentInfoClass.middleName);
            labelAddress.Text = delegateAddress(StudentInfoClass.address);
            labelAge.Text = delegateAge(StudentInfoClass.age).ToString();
            labelContactNum.Text = delegateContactNum(StudentInfoClass.contactNo).ToString();
            labelStudentNum.Text = delegateStudentNum(StudentInfoClass.studentNo).ToString();
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FrmConfirmation_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
