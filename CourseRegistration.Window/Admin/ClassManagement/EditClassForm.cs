using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;

namespace CourseRegistration.Window
{
    public partial class EditClassForm : Form
    {
        private readonly Class? _class;
        public EditClassForm(Class courseClass)
        {
            InitializeComponent();

            _class = courseClass;

            courseNameCombo.DataSource = CourseService.GetAll();
            courseNameCombo.DisplayMember = "CourseName";

            classNameTextBox.Text = _class.ClassName;
            courseNameCombo.Text = _class.CourseName;
            instructorTextBox.Text = _class.Instructor;
            capacityNumeric.Value = _class.Capacity;
            startDateTimePicker.Value = _class.StartDate;
            endDateTimePicker.Value = _class.EndDate;
            satCheckBox.Checked = _class.Schedule.Contains("Sat");
            sunCheckBox.Checked = _class.Schedule.Contains("Sun");
            monCheckBox.Checked = _class.Schedule.Contains("Mon");
            tueCheckBox.Checked = _class.Schedule.Contains("Tue");
            wedCheckBox.Checked = _class.Schedule.Contains("Wed");
            thuCheckBox.Checked = _class.Schedule.Contains("Thu");
            friCheckBox.Checked = _class.Schedule.Contains("Fri");
            isActiveCheckBox.Checked = _class.IsActive;

            string[] parts = _class.Schedule.Split(' ');
            startTimePicker.Value = DateTime.Parse(parts[1] + " " + parts[2]);
            endTimePicker.Value = DateTime.Parse(parts[4] + " " + parts[5]);

        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_class == null) return;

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
                    Id = _class.Id,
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

                TransactionResult result = ClassService.Edit(courseClass);

                if (result.IsSucceeded)
                {
                    MessageBox.Show("Changes saved successfully.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Could not save changes.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while saving class changes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while saving class changes. Please contact the system admin.");
            }
        }

    }
}
