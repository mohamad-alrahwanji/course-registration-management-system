using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using System.Text.RegularExpressions;

namespace CourseRegistration.Window
{
    public partial class CourseManagementForm : Form
    {
        public CourseManagementForm()
        {
            InitializeComponent();

            coursesGrid.DataSource = CourseService.GetAll();
        }

        private void addCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                Course course = new Course
                {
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

                TransactionResult result = CourseService.Add(course);

                if (result.IsSucceeded)
                {
                    coursesGrid.DataSource = CourseService.GetAll();
                    MessageBox.Show("Course added successfully.");
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "The course could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the course. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while adding the course. Please contact the system admin.");
            }
        }

        private void deleteCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                Course? selectedCourse = coursesGrid.CurrentRow?.DataBoundItem as Course;

                if (selectedCourse == null)
                {
                    MessageBox.Show("Please select a course to delete.");
                    return;
                }

                DialogResult answer = MessageBox.Show($"Are you sure you want to delete {selectedCourse.CourseName}?", "Confirm deletion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                TransactionResult result = CourseService.Delete(selectedCourse);

                if (result.IsSucceeded)
                {
                    coursesGrid.DataSource = CourseService.GetAll();
                    MessageBox.Show("Course has been deleted successfully.");
                }
                else
                {
                    MessageBox.Show(result.Errors?.FirstOrDefault()?.Message ?? "Course could not be deleted.");
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the course. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while deleting the course. Please contact the system admin.");
            }
        }

        private void editCourseButton_Click(object sender, EventArgs e)
        {
            try
            {
                Course? selectedCourse = coursesGrid.CurrentRow?.DataBoundItem as Course;
                if (selectedCourse == null)
                {
                    MessageBox.Show("Please select a course to edit.");
                    return;
                }

                EditCourseForm editCourseForm = new EditCourseForm(selectedCourse);
                DialogResult result = editCourseForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    coursesGrid.DataSource = CourseService.Search(courseSearchTextBox.Text);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the course. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while editing the course. Please contact the system admin.");
            }
        }

        private void courseSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                coursesGrid.DataSource = CourseService.Search(courseSearchTextBox.Text);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for courses. Please refer to exception details.", ex);
                MessageBox.Show("An error occurred while searching for courses. Please contact the system admin.");
            }
        }
    }
}
