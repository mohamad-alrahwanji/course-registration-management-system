using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;

namespace CourseRegistration.Window
{
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();

            usersGrid.DataSource = UserService.GetAll();

            DataGridViewColumn? passwordColumn = usersGrid.Columns["PasswordHash"];

            if (passwordColumn != null)
            {
                passwordColumn.Visible = false;
            }
        }

        private void AddAdminButton_Click(object sender, EventArgs e)
        {
            try
            {
                UserWithPassword user = new UserWithPassword
                {
                    Username = adminUsernameTextBox.Text,
                    FullName = adminFullNameTextBox.Text,
                    Role = "Administrator",
                    IsActive = adminIsActiveCheckBox.Checked,
                    Password = adminPasswordTextBox.Text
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

                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    MessageBox.Show("Password is required.");
                    return;
                }

                if (user.Password.Length < 8)
                {
                    MessageBox.Show("Password must be at least 8 characters.");
                    return;
                }

                if (user.Password != adminConfirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

                TransactionResult result = UserService.Add(user);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Admin added successfully.");
                    usersGrid.DataSource = UserService.Search(userSearchTextBox.Text);
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Admin could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the admin. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while adding the admin. Please contact the system admin.");
            }
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                usersGrid.DataSource = UserService.Search(userSearchTextBox.Text);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for users. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while searching for users. Please contact the system admin.");
            }
        }

        private void editUserButton_Click(object sender, EventArgs e)
        {
            try
            {
                User? selectedUser = usersGrid.CurrentRow?.DataBoundItem as User;

                if (selectedUser == null)
                {
                    MessageBox.Show("Please select a user to edit.");
                    return;
                }

                if (selectedUser.Role == "Student")
                {
                    MessageBox.Show("Student accounts must be edited from Student Management.");
                    return;
                }

                EditUserForm editForm = new EditUserForm(selectedUser);
                DialogResult result = editForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    usersGrid.DataSource = UserService.Search(userSearchTextBox.Text);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the user. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while editing the user. Please contact the system admin.");
            }
        }

        private void deleteUserButton_Click(object sender, EventArgs e)
        {
            try
            {
                User? selectedUser = usersGrid.CurrentRow?.DataBoundItem as User;

                if (selectedUser == null)
                {
                    MessageBox.Show("Please select a user to delete.");
                    return;
                }

                if (selectedUser.Role == "Student")
                {
                    MessageBox.Show("Student accounts must be deleted from Student Management.");
                    return;
                }

                DialogResult answer = MessageBox.Show($"Are you sure you want to delete {selectedUser.Username}?", "Confirm Deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                TransactionResult result = UserService.Delete(selectedUser);

                if (result.IsSucceeded)
                {
                    usersGrid.DataSource = UserService.Search(userSearchTextBox.Text);
                    MessageBox.Show("User has been deleted successfully.");
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "User could not be deleted.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the user. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while deleting the user. Please contact the system admin.");
            }
        }

        private void AddStudentButton_Click(object sender, EventArgs e)
        {
            try
            {
                UserWithPassword user = new UserWithPassword
                {
                    Username = stdUsernameTextBox.Text,
                    FullName = stdFullNameTextBox.Text,
                    IsActive = stdIsActiveCheckBox.Checked,
                    Password = stdPasswordTextBox.Text
                };

                Student student = new Student
                {
                    StudentNumber = studentNumberTextBox.Text,
                    Email = emailTextBox.Text,
                    Phone = phoneTextBox.Text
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

                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    MessageBox.Show("Password is required.");
                    return;
                }

                if (user.Password.Length < 8)
                {
                    MessageBox.Show("Password must be at least 8 characters.");
                    return;
                }

                if (!Regex.IsMatch(student.StudentNumber, @"^\d{10}$"))
                {
                    MessageBox.Show("Student number must exactly be 10 digits.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(student.Email))
                {
                    MessageBox.Show("Email cannot be empty.");
                    return;
                }

                if (!Regex.IsMatch(student.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Invalid email address.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(student.Phone))
                {
                    MessageBox.Show("Phone cannot be empty.");
                    return;
                }

                if (!Regex.IsMatch(student.Phone, @"^\+?[0-9]{7,15}$"))
                {
                    MessageBox.Show("Invalid phone number.");
                    return;
                }

                if (user.Password != stdConfirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

                TransactionResult result = StudentService.Add(user, student);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Student added successfully.");
                    usersGrid.DataSource = UserService.Search(userSearchTextBox.Text);
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Student could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the student. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while adding the student. Please contact the system admin.");
            }
        }
    }
}
