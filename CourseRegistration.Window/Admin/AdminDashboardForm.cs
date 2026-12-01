using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.Window
{
    public partial class AdminDashboardForm : Form
    {
        private readonly User _currentUser;
        public AdminDashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            welcomeLabel.Text = $"Welcome, {user.FullName}";
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            try
            {
                UserManagementForm userManagementForm = new UserManagementForm();
                userManagementForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening user management. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening user management. Please contact the system admin.");
            }
        }

        private void ManageCoursesButton_Click(object sender, EventArgs e)
        {
            try
            {
                CourseManagementForm courseManagementForm = new CourseManagementForm();
                courseManagementForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening course management. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening course management. Please contact the system admin.");
            }
        }

        private void manageClassesButton_Click(object sender, EventArgs e)
        {
            try
            {
                ClassManagementForm classManagementForm = new ClassManagementForm();
                classManagementForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening class management. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening class management. Please contact the system admin.");
            }
        }

        private void manageStudentsButton_Click(object sender, EventArgs e)
        {
            try
            {
                StudentManagementForm studentManagementForm = new StudentManagementForm();
                studentManagementForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening student management. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening student management. Please contact the system admin.");
            }
        }

        private void registrationReportButton_Click(object sender, EventArgs e)
        {
            try
            {
                RegistrationReportForm registrationReportForm = new RegistrationReportForm();
                registrationReportForm.ShowDialog(this);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while opening the registration report. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while opening the registration report. Please contact the system admin.");
            }
        }
    }
}
