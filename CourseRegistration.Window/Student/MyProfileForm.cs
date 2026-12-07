using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using System.Text.RegularExpressions;

namespace CourseRegistration.Window
{
    public partial class MyProfileForm : Form
    {
        private readonly Student _student;
        public MyProfileForm(Student student)
        {
            InitializeComponent();

            _student = student;

            usernameTextBox.Text = _student.Username;
            fullNameTextBox.Text = _student.FullName;
            studentNumberTextBox.Text = _student.StudentNumber;
            emailTextBox.Text = _student.Email;
            phoneTextBox.Text = _student.Phone;
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            try
            {
                Student student = new Student
                {
                    Id = _student.Id,
                    UserId = _student.UserId,
                    Username = usernameTextBox.Text,
                    FullName = fullNameTextBox.Text,
                    Email = emailTextBox.Text,
                    Phone = phoneTextBox.Text
                };

                if (string.IsNullOrWhiteSpace(student.Username))
                {
                    MessageBox.Show("Username cannot be empty.");
                    return;
                }

                if (student.Username.Length > 50)
                {
                    MessageBox.Show("Username cannot exceed 50 characters.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(student.FullName))
                {
                    MessageBox.Show("Full name cannot be empty.");
                    return;
                }

                if (student.FullName.Length > 100)
                {
                    MessageBox.Show("Full name cannot exceed 100 characters.");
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

                string newPassword = newPasswordTextBox.Text;

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    if (newPassword.Length < 8)
                    {
                        MessageBox.Show("Password must be at least 8 characters.");
                        return;
                    }

                    if (newPassword != confirmPasswordTextBox.Text)
                    {
                        MessageBox.Show("Passwords do not match.");
                        return;
                    }
                }

                TransactionResult result = StudentService.UpdateStudentProfile(student, newPassword);

                if (!result.IsSucceeded)
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Changes could not be saved.");
                    return;
                }

                MessageBox.Show("Profile updated successfully.");
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while updating the student profile. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while updating your profile. Please contact the system admin.");
            }
        }
    }
}
