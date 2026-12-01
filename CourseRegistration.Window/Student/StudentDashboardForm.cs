using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.Window
{
    public partial class StudentDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly Student _currentStudent;
        public StudentDashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _currentStudent = StudentService.GetByUserId(_currentUser.Id);

            welcomeLabel.Text = $"Welcome, {user.FullName}";
        }

        private void BrowsesClassesButton_Click(object sender, EventArgs e)
        {
            try
            {
                BrowseClassesForm availableClassesForm = new BrowseClassesForm(_currentStudent);
                availableClassesForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening available classes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening available classes. Please contact the system admin.");
            }
        }

        private void registrationHistoryButton_Click(object sender, EventArgs e)
        {
            try
            {
                RegistrationHistoryForm registrationHistoryForm = new RegistrationHistoryForm(_currentStudent);
                registrationHistoryForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening registration history. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening registration history. Please contact the system admin.");
            }
        }

        private void myProfileButton_Click(object sender, EventArgs e)
        {
            try
            {
                Student student = StudentService.GetByUserId(_currentUser.Id);
                MyProfileForm profileForm = new MyProfileForm(student);
                profileForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening the student profile. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening your profile. Please contact the system admin.");
            }
        }
    }
}
