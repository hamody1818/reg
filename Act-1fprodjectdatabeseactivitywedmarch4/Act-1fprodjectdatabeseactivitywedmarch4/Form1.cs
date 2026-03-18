using Act_1fprodjectdatabeseactivitywedmarch4.StudentApp;

namespace Act_1fprodjectdatabeseactivitywedmarch4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chkShowpass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowpass.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '•';
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //.trim() removes empty/extra spaces
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //check if the username or password is empty
            if (username == "")
            {
                MessageBox.Show("Please enter username");
                return; //it will make the whole process stop
            }
            else if (password == "")
            {
                MessageBox.Show("Please enter password");
                return; //it will make the whole preocess stop
            }
            DBConnect dBConnect = new DBConnect();

            try
            {
                dBConnect.Open();

                String query = "SELECT COUNT(*) FROM student_account WHERE username=@username AND password=@password";

                MySql.Data.MySqlClient.MySqlCommand cmb = new MySql.Data.MySqlClient.MySqlCommand(query, dBConnect.Connection);

                cmb.Parameters.AddWithValue("@username", username);
                cmb.Parameters.AddWithValue("@password", password);

                int count = Convert.ToInt32(cmb.ExecuteScalar());

                cmb.Dispose();

                if (count == 0)
                {
                    MessageBox.Show("Incorrect Username or Password");
                }
                else
                {
                    MessageBox.Show("Login Successfuly");
                    new frmDashBoard().Show();
                    this.Hide();
                }
            }

            catch
            {
                MessageBox.Show("Something Went Wrong");
            }
            finally
            {
                dBConnect.Close();
            }
        }
        
    }
}