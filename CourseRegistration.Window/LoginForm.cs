using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.Window
{
    public partial class LoginForm : Form
    {   
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                User user = UserService.Login(usernameTextBox.Text, passwordTextBox.Text);

                Form dashboard;

                if (user.Role == "Administrator")
                {
                    dashboard = new AdminDashboardForm(user);
                }
                else
                {
                    dashboard = new StudentDashboardForm(user);
                }

                Hide();

                dashboard.ShowDialog(this);

                passwordTextBox.Clear();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while logging in. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while logging in. Please contact the system admin.");
            }
            finally
            {
                Show();
            }
        }

        private void showPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }
    }
}
