using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using System.Text.RegularExpressions;

namespace CourseRegistration.Window
{
    public partial class EditCourseForm : Form
    {
        private readonly Course? _course;
        public EditCourseForm()
        {
            InitializeComponent();
        }

        public EditCourseForm(Course course)
        {
            InitializeComponent();

            _course = course;

            courseCodeTextBox.Text = course.CourseCode;
            courseNameTextBox.Text = course.CourseName;
            creditHoursNumeric.Value = course.CreditHours;
            descriptionTextBox.Text = course.Description ?? string.Empty;
            isActiveCheckBox.Checked = course.IsActive;
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_course == null) return;

                Course course = new Course
                {
                    Id = _course.Id,
                    CourseCode = courseCodeTextBox.Text,
                    CourseName = courseNameTextBox.Text,
                    CreditHours = (int)creditHoursNumeric.Value,
                    Description = string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? null : descriptionTextBox.Text,
                    IsActive = isActiveCheckBox.Checked
                };

                if (!Regex.IsMatch(course.CourseCode, @"^[A-Z]{2}[0-9]{3}$"))
                {
                    MessageBox.Show("Course code format must be 2 uppercase letters followed by 3 digits.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(course.CourseName))
                {
                    MessageBox.Show("Course name cannot be empty.");
                    return;
                }

                if (course.CreditHours < 0 || course.CreditHours > 15)
                {
                    MessageBox.Show("Credit Hours must be between 0 and 15.");
                    return;
                }

                if (course.CourseName.Length > 100)
                {
                    MessageBox.Show("Course name cannot exceed 100 characters.");
                    return;
                }

                if (course.Description?.Length > 255)
                {
                    MessageBox.Show("Description cannot exceed 255 characters.");
                    return;
                }

                TransactionResult result = CourseService.Edit(course);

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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while saving course changes. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while saving course changes. Please contact the system admin.");
            }
        }
    }
}
