using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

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
                    Phone = phoneTextBox.Text,
                };

                User user = new User
                {
                    Id = _student.UserId,
                    Username = stdUsernameTextBox.Text,
                    FullName = stdFullNameTextBox.Text,
                    IsActive = stdIsActiveCheckBox.Checked,
                };

                if (stdNewPasswordTextBox.Text != stdConfirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }
            
                bool changesSaved = StudentService.Edit(student, user, stdNewPasswordTextBox.Text);

                if(changesSaved)
                {
                    MessageBox.Show("Changes saved successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Changes could not be saved.");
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
