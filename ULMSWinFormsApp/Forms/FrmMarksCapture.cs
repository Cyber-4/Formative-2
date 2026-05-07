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
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            MarkRecord record = new MarkRecord();
            record.StudentId = txtMarkStudentId.Text;
            record.StudentName = txtMarkStudentName.Text;

            // Validation & Boundary Checks
            if (!double.TryParse(txtSubject1.Text, out double sub1) ||
                !double.TryParse(txtSubject2.Text, out double sub2) ||
                !double.TryParse(txtSubject3.Text, out double sub3))
            {
                MessageBox.Show("Please enter valid numeric values for all subjects.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (sub1 < 0 || sub1 > 100 || sub2 < 0 || sub2 > 100 || sub3 < 0 || sub3 > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.", "Boundary Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            record.Subject1 = sub1;
            record.Subject2 = sub2;
            record.Subject3 = sub3;

            // Corrected BODMAS logic
            record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3;
            record.ResultStatus = record.Average >= 50 ? "PASS" : "FAIL";

            txtMarksOutput.Text = $"Marks processed successfully!\r\nStudent ID: {record.StudentId}\r\nStudent Name: {record.StudentName}\r\nAverage: {Math.Round(record.Average, 2)}\r\nFinal Result: {record.ResultStatus}";
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
