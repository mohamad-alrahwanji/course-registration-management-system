using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class EditUserForm : Form
    {
        private readonly User? _user;

        public EditUserForm(User user)
        {
            InitializeComponent();

            _user = user;

            usernameTextBox.Text = _user.Username;
            fullNameTextBox.Text = _user.FullName;
            roleCombo.Text = _user.Role;
            isActiveCheckBox.Checked = _user.IsActive;
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_user == null) return;

                UserWithPassword user = new UserWithPassword
                {
                    Id = _user.Id,
                    Username = usernameTextBox.Text,
                    FullName = fullNameTextBox.Text,
                    Role = roleCombo.Text,
                    IsActive = isActiveCheckBox.Checked,
                    Password = newPasswordTextBox.Text
                };

                if (string.IsNullOrWhiteSpace(user.Username))
                {
                    MessageBox.Show("Username cannot be empty.");
                    return;
                }

                if (user.Username.Length > 50)
                {
                    MessageBox.Show("Username cannot exceed 50 characters.");
                    return;
                }

                if (user.Role != "Student" && user.Role != "Administrator")
                {
                    MessageBox.Show("Invalid role selected.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(user.FullName))
                {
                    MessageBox.Show("Full name cannot be empty.");
                    return;
                }

                if (user.FullName.Length > 100)
                {
                    MessageBox.Show("Full name cannot exceed 100 characters.");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(user.Password) && user.Password.Length < 8)
                {
                    MessageBox.Show("New password must be at least 8 characters.");
                    return;
                }

                if (user.Password != confirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

                TransactionResult result = UserService.Edit(user);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Changes saved successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Could not save changes.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while saving user changes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while saving user changes. Please contact the system admin.");
            }
        }
    }
}
