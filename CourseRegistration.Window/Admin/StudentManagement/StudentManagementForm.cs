using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class StudentManagementForm : Form
    {

        public StudentManagementForm()
        {
            InitializeComponent();

            studentsGrid.DataSource = StudentService.GetAll();
            studentsGrid.Columns["UserId"]?.Visible = false;
        }

        private void searchStudentsTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                studentsGrid.DataSource = StudentService.Search(studentsSearchTextBox.Text);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for students. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while searching for students. Please contact the system admin.");
            }
        }

        private void deleteStudentButton_Click(object sender, EventArgs e)
        {
            try
            {
                Student? selectedStudent = studentsGrid.CurrentRow?.DataBoundItem as Student;

                if (selectedStudent == null)
                {
                    MessageBox.Show("Please select a student to delete.");
                    return;
                }

                DialogResult answer = MessageBox.Show($"Are you sure you want to delete {selectedStudent.FullName}'s account?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                TransactionResult result = StudentService.Delete(selectedStudent);

                if (result.IsSucceeded)
                {
                    studentsGrid.DataSource = StudentService.Search(studentsSearchTextBox.Text);
                    MessageBox.Show("Student and login account deleted successfully.");
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Student could not be deleted. Refresh and try again.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the student. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while deleting the student. Please contact the system admin.");
            }
        }

        private void editStudentButton_Click(object sender, EventArgs e)
        {
            try
            {
                Student? selectedStudent = studentsGrid.CurrentRow?.DataBoundItem as Student;

                if (selectedStudent == null)
                {
                    MessageBox.Show("Please select a student to edit.");
                    return;
                }

                EditStudentForm editForm = new EditStudentForm(selectedStudent);
                DialogResult result = editForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    studentsGrid.DataSource = StudentService.Search(studentsSearchTextBox.Text);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the student. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while editing the student. Please contact the system admin.");
            }
        }
    }
}
