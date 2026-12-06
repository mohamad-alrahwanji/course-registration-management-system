using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class RegistrationHistoryForm : Form
    {
        private readonly Student _student;
        public RegistrationHistoryForm(Student student)
        {
            InitializeComponent();

            _student = student;

            myRegistrationsGrid.DataSource = RegistrationService.GetByStudentId(_student.Id);
            myRegistrationsGrid.Columns["Id"]?.Visible = false;
            myRegistrationsGrid.Columns["StudentId"]?.Visible = false;
            myRegistrationsGrid.Columns["ClassId"]?.Visible = false;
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

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                TransactionResult result = RegistrationService.Cancel(selectedRegistration.Id);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Registration cancelled successfully.");
                    myRegistrationsGrid.DataSource = RegistrationService.GetByStudentId(_student.Id);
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
