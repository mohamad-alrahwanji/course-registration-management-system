namespace CourseRegistration.Window
{
    partial class StudentManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            studentsGrid = new DataGridView();
            studentsSearchTextBox = new TextBox();
            editStudentButton = new Button();
            deleteStudentButton = new Button();
            ((System.ComponentModel.ISupportInitialize)studentsGrid).BeginInit();
            SuspendLayout();
            // 
            // studentsGrid
            // 
            studentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            studentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentsGrid.Location = new Point(50, 29);
            studentsGrid.Margin = new Padding(4, 4, 4, 4);
            studentsGrid.Name = "studentsGrid";
            studentsGrid.RowHeadersWidth = 51;
            studentsGrid.Size = new Size(894, 574);
            studentsGrid.TabIndex = 0;
            // 
            // studentsSearchTextBox
            // 
            studentsSearchTextBox.Location = new Point(49, 649);
            studentsSearchTextBox.Margin = new Padding(4, 4, 4, 4);
            studentsSearchTextBox.Name = "studentsSearchTextBox";
            studentsSearchTextBox.PlaceholderText = "Search for student here...";
            studentsSearchTextBox.Size = new Size(403, 31);
            studentsSearchTextBox.TabIndex = 1;
            studentsSearchTextBox.TextChanged += searchStudentsTextBox_TextChanged;
            // 
            // editStudentButton
            // 
            editStudentButton.Location = new Point(626, 646);
            editStudentButton.Margin = new Padding(4, 4, 4, 4);
            editStudentButton.Name = "editStudentButton";
            editStudentButton.Size = new Size(146, 36);
            editStudentButton.TabIndex = 2;
            editStudentButton.Text = "Edit Student";
            editStudentButton.UseVisualStyleBackColor = true;
            editStudentButton.Click += editStudentButton_Click;
            // 
            // deleteStudentButton
            // 
            deleteStudentButton.Location = new Point(792, 646);
            deleteStudentButton.Margin = new Padding(4, 4, 4, 4);
            deleteStudentButton.Name = "deleteStudentButton";
            deleteStudentButton.Size = new Size(152, 36);
            deleteStudentButton.TabIndex = 3;
            deleteStudentButton.Text = "Delete Student";
            deleteStudentButton.UseVisualStyleBackColor = true;
            deleteStudentButton.Click += deleteStudentButton_Click;
            // 
            // StudentManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(994, 729);
            Controls.Add(deleteStudentButton);
            Controls.Add(editStudentButton);
            Controls.Add(studentsSearchTextBox);
            Controls.Add(studentsGrid);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "StudentManagementForm";
            Text = "StudentManagementForm";
            ((System.ComponentModel.ISupportInitialize)studentsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView studentsGrid;
        private TextBox studentsSearchTextBox;
        private Button editStudentButton;
        private Button deleteStudentButton;
    }
}