using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        // Added tracking list at the top of the class
        private List<string> sessionEnrollments = new List<string>();

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnrollStudentId.Text) || string.IsNullOrWhiteSpace(cmbCourse.Text))
            {
                MessageBox.Show("Please enter a Student ID and select a Course.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create a unique identifier combining the Student and the Course
            string uniqueEnrollmentKey = txtEnrollStudentId.Text.Trim() + "|" + cmbCourse.Text;

            // Duplicate prevention logic per student
            if (sessionEnrollments.Contains(uniqueEnrollmentKey))
            {
                MessageBox.Show("This student is already enrolled in this specific course.", "Duplicate Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = txtEnrollStudentId.Text,
                StudentName = txtEnrollStudentName.Text,
                CourseName = cmbCourse.Text,
                Semester = cmbSemester.Text
            };

            // Add the unique key to our tracking list
            sessionEnrollments.Add(uniqueEnrollmentKey);

            txtEnrollmentOutput.Text = $"Enrollment completed successfully!\r\nStudent ID: {enrollment.StudentId}\r\nStudent Name: {enrollment.StudentName}\r\nCourse: {enrollment.CourseName}\r\nSemester: {enrollment.Semester}";
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
            sessionEnrollments.Clear();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
