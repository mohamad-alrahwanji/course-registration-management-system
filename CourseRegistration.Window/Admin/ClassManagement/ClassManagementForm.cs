using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class ClassManagementForm : Form
    {
   
        public ClassManagementForm()
        {
            InitializeComponent();

            startTimePicker.Value = DateTime.Today.AddHours(9);
            endTimePicker.Value = DateTime.Today.AddHours(10);

            classGridView.DataSource = ClassService.GetAll();
            classGridView.Columns["CourseId"]?.Visible = false;

            courseNameCombo.DataSource = CourseService.GetAll();
            courseNameCombo.DisplayMember = "CourseName";
        }

        private void AddClassButton_Click(object sender, EventArgs e)
        {
            Course? selectedCourse = courseNameCombo.SelectedItem as Course;

            if (selectedCourse == null)
            {
                MessageBox.Show("Please select a course.");
                return;
            }

            List<string> days = new List<string>();

            if (sunCheckBox.Checked) days.Add("Sun");
            if (monCheckBox.Checked) days.Add("Mon");
            if (tueCheckBox.Checked) days.Add("Tue");
            if (wedCheckBox.Checked) days.Add("Wed");
            if (thuCheckBox.Checked) days.Add("Thu");
            if (friCheckBox.Checked) days.Add("Fri");
            if (satCheckBox.Checked) days.Add("Sat");

            if (days.Count == 0)
            {
                MessageBox.Show("Please select at least one day.");
                return;
            }

            if (startTimePicker.Value.TimeOfDay >= endTimePicker.Value.TimeOfDay)
            {
                MessageBox.Show("Start time must be before end time.");
                return;
            }

            string schedule = $"{string.Join("/", days)} {startTimePicker.Value:h:mm tt} - {endTimePicker.Value:h:mm tt}";

            Class courseClass = new Class
            {
                CourseId = selectedCourse.Id,
                ClassName = classNameTextBox.Text,
                Instructor = instructorTextBox.Text,
                Capacity = (int)capacityNumeric.Value,
                StartDate = startDateTimePicker.Value.Date,
                EndDate = endDateTimePicker.Value.Date,
                Schedule = schedule,
                IsActive = isActiveCheckBox.Checked
            };

            if (string.IsNullOrWhiteSpace(courseClass.ClassName))
            {
                MessageBox.Show("Class name can not be empty.");
                return;
            }

            if (courseClass.ClassName.Length > 50)
            {
                MessageBox.Show("Class name can not exceed 50 characters.");
                return;
            }

            if (string.IsNullOrWhiteSpace(courseClass.Instructor))
            {
                MessageBox.Show("Instructor can not be empty.");
                return;
            }

            if (courseClass.Instructor.Length > 50)
            {
                MessageBox.Show("Instructor can not exceed 50 characters.");
                return;
            }

            if (courseClass.Capacity <= 0)
            {
                MessageBox.Show("Capacity must be greater than zero.");
                return;
            }

            if (courseClass.StartDate >= courseClass.EndDate)
            {
                MessageBox.Show("Start Date must be before End Date.");
                return;
            }

            if (string.IsNullOrWhiteSpace(courseClass.Schedule))
            {
                MessageBox.Show("Schedule can not be empty.");
                return;
            }

            try
            {
                TransactionResult result = ClassService.Add(courseClass);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Class added successfully.");
                    classGridView.DataSource = ClassService.Search(classSearchTextBox.Text);
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Class could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the class. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while adding your class. Please contact the system admin.");
            }
        }

        private void DeleteClassButton_Click(object sender, EventArgs e)
        {
            Class? selectedClass = classGridView.CurrentRow?.DataBoundItem as Class;

            if (selectedClass == null)
            {
                MessageBox.Show("Please select a class to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show($"Are you sure you want to delete {selectedClass.CourseName} from {selectedClass.ClassName}?",
                "Confirm deletion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                TransactionResult result = ClassService.Delete(selectedClass);

                if (result.IsSucceeded)
                {
                    classGridView.DataSource = ClassService.GetAll();
                    MessageBox.Show("Class has been deleted successfully.");
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Class could not be deleted.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the class. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while deleting the class. Please contact the system admin.");
            }
        }

        private void editClassButton_Click(object sender, EventArgs e)
        {
            try
            {
                Class? selectedClass = classGridView.CurrentRow?.DataBoundItem as Class;

                if (selectedClass == null)
                {
                    MessageBox.Show("Please select a class to edit.");
                    return;
                }

                EditClassForm editClassForm = new EditClassForm(selectedClass);
                DialogResult result = editClassForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    classGridView.DataSource = ClassService.Search(classSearchTextBox.Text);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the class. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while editing the class. Please contact the system admin.");
            }
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                classGridView.DataSource = ClassService.Search(classSearchTextBox.Text);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for classes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while searching for classes. Please contact the system admin.");
            }
        }
    }
}
