namespace AccountRegistration
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtStudentNo.Text, out long studentNo) ||
                !long.TryParse(txtAge.Text, out long age) ||
                !long.TryParse(txtContactNo.Text, out long contactNo))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            StudentInfoClass.StudentNo = studentNo;
            StudentInfoClass.Program = cbProgram.Text;
            StudentInfoClass.LastName = txtLastName.Text;
            StudentInfoClass.FirstName = txtFirstName.Text;
            StudentInfoClass.MiddleName = txtMiddleName.Text;
            StudentInfoClass.Age = age;
            StudentInfoClass.ContactNo = contactNo;
            StudentInfoClass.Address = txtAddress.Text;

            FrmConfirm confirm = new FrmConfirm();

            if (confirm.ShowDialog() == DialogResult.OK)
            {
                txtStudentNo.Clear();
                cbProgram.SelectedIndex = -1;
                txtLastName.Clear();
                txtFirstName.Clear();
                txtMiddleName.Clear();
                txtAge.Clear();
                txtContactNo.Clear();
                txtAddress.Clear();
            }
        }
    }
}
