using GeniyIdiotLibrary;

namespace GeniyIdiotWinFormsApp
{
    public partial class UserNameForm : Form
    {
      
        public UserNameForm()
        {
            InitializeComponent();
        }

        private void userNameFormCloseButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validation.IsUserNameValid(userNameTextBox.Text))
                    this.Close();
            }
            catch (ArgumentException errorMessage)
            {
                userNameTextBox.Clear();
                MessageBox.Show(errorMessage.Message);
            }
            catch (Exception errorMessage)
            {
                userNameTextBox.Clear();
                MessageBox.Show(errorMessage.Message);
            }
        }

        private void ApplicationExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
