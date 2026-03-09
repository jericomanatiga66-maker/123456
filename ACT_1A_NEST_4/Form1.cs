namespace ACT_1A_NEST_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin")
            {
                if (password == "1234")
                {
                    MessageBox.Show("Successful Login", "login");
                    Form2 admin  = new Form2();
                    admin.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Incorrect password, Please Try Again", "Login");
                }
            }
            else
            {
                MessageBox.Show("Invalid User", "Login");
            }
        }
    }
}
