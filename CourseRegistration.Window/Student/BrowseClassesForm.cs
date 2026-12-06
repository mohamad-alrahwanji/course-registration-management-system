using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class BrowseClassesForm : Form
    {
        private readonly Student _student;
        public BrowseClassesForm(Student student)
        {
            InitializeComponent();

            _student = student;

            availableClassesGrid.DataSource = ClassService.GetActive();
            availableClassesGrid.Columns["CourseId"]?.Visible = false;
            availableClassesGrid.Columns["IsActive"]?.Visible = false;

            myRegistrationsGrid.DataSource = RegistrationService.GetActiveByStudentId(student.Id);
            myRegistrationsGrid.Columns["Id"]?.Visible = false;
            myRegistrationsGrid.Columns["StudentId"]?.Visible = false;
            myRegistrationsGrid.Columns["ClassId"]?.Visible = false;

        }

        private void registerClassButton_Click(object sender, EventArgs e)
        {
            try
            {
                Class? selectedClass = availableClassesGrid.CurrentRow?.DataBoundItem as Class;

                if (selectedClass == null)
                {
                    MessageBox.Show("Please select a class to register for.");
                    return;
                }

                Registration registration = new Registration
                {
                    StudentId = _student.Id,
                    ClassId = selectedClass.Id,
                    Schedule = selectedClass.Schedule
                };

                TransactionResult result = RegistrationService.Add(registration);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Class registered successfully.");
                    availableClassesGrid.DataSource = ClassService.SearchActive(searchClassTextBox.Text);
                    myRegistrationsGrid.DataSource = RegistrationService.GetActiveByStudentId(_student.Id);
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Could not register for class.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while registering for the class. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while registering for the class. Please contact the system admin.");
            }
        }

        private void searchClassTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                availableClassesGrid.DataSource = ClassService.SearchActive(searchClassTextBox.Text);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for available classes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while searching for available classes. Please contact the system admin.");
            }
        }

        private void CancelRegistrationButton_Click(object sender, EventArgs e)
        {
            try
            {
                Registration? selectedRegistration = myRegistrationsGrid.CurrentRow?.DataBoundItem as Registration;

                if (selectedRegistration == null)
                {
                    MessageBox.Show("Please select a registration to cancel.");
                    return;
                }

                DialogResult answer = MessageBox.Show("Are you sure you want to cancel this registration?", "Confirm Selection",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                TransactionResult result = RegistrationService.Cancel(selectedRegistration.Id);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Registration cancelled successfully.");

                    myRegistrationsGrid.DataSource = RegistrationService.GetActiveByStudentId(_student.Id);

                    availableClassesGrid.DataSource = ClassService.SearchActive(searchClassTextBox.Text);
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Registration could not be cancelled.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while cancelling the registration. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while cancelling the registration. Please contact the system admin.");
            }
        }
    }
}
