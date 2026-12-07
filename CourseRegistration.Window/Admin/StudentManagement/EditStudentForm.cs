using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using System.Text.RegularExpressions;

namespace CourseRegistration.Window
{
    public partial class EditStudentForm : Form
    {
        private readonly Student _student;
        public EditStudentForm(Student student)
        {
            InitializeComponent();

            _student = student;

            stdUsernameTextBox.Text = student.Username;
            stdFullNameTextBox.Text = student.FullName;
            studentNumberTextBox.Text = student.StudentNumber;
            emailTextBox.Text = student.Email;
            phoneTextBox.Text = student.Phone;
            stdIsActiveCheckBox.Checked = student.IsActive;
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            try
            {
                Student student = new Student
                {
                    Id = _student.Id,
                    UserId = _student.UserId,
                    StudentNumber = studentNumberTextBox.Text,
                    Email = emailTextBox.Text,
                    Phone = phoneTextBox.Text
                };

                UserWithPassword user = new UserWithPassword
                {
                    Id = _student.UserId,
                    Username = stdUsernameTextBox.Text,
                    FullName = stdFullNameTextBox.Text,
                    IsActive = stdIsActiveCheckBox.Checked,
                    Password = stdNewPasswordTextBox.Text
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

                if (!string.IsNullOrWhiteSpace(user.Password) && user.Password.Length < 8)
                {
                    MessageBox.Show("Password must be at least 8 characters.");
                    return;
                }

                if (user.Password != stdConfirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

                TransactionResult result = StudentService.Edit(student, user);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Changes saved successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Changes could not be saved.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while saving student changes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while saving student changes. Please contact the system admin.");
            }
        }
    }
}
