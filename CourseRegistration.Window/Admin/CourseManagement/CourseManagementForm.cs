using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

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

            
                bool added = CourseService.Add(course);

                if (added)
                {
                    coursesGrid.DataSource = CourseService.GetAll();
                    MessageBox.Show("Course added successfully.");
                }

                else MessageBox.Show("The course could not be added.");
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

            
                bool isDeleted = CourseService.Delete(selectedCourse);

                if (isDeleted)
                {
                    coursesGrid.DataSource = CourseService.GetAll();
                    MessageBox.Show("Course has been deleted successfully.");
                }

                else MessageBox.Show("Course could not be deleted.");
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
