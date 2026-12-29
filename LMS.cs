using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Windows.Forms;
using System.Xml;

namespace Assignemt_4._3
{
    public partial class LMS : Form
    {
        private List<Student> students = new List<Student>();
        private bool hasUnsavedChanges;

        public LMS()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dataGridViewLMS_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                var newStudent = StudentRecords.Create(txtStudID.Text, txtStudName.Text, txtGPA.Text, CultureInfo.CurrentCulture);
                if (students.Any(student => student.ID == newStudent.ID))
                    throw new ArgumentException("Student IDs must be unique.");
                students.Add(newStudent);
                hasUnsavedChanges = true;
                txtStudID.Clear();
                txtStudName.Clear();
                txtGPA.Clear();
                RefreshData();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid student", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshData()
        {
            dataGridViewLMS.DataSource = null;
            dataGridViewLMS.DataSource = students;
            dataGridViewLMS.ClearSelection();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = dataGridViewLMS.SelectedRows.Count == 1
                ? dataGridViewLMS.SelectedRows[0].DataBoundItem as Student : null;
            if (selected == null)
            {
                MessageBox.Show("Select a student to delete.");
                return;
            }
            if (MessageBox.Show("Delete " + selected.Name + " (ID " + selected.ID + ")?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                students.Remove(selected);
                hasUnsavedChanges = true;
                RefreshData();
            }
        }

        private void LMS_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "Student records (*.xml)|*.xml", DefaultExt = "xml", AddExtension = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    StudentRecords.Save(dialog.FileName, students);
                    hasUnsavedChanges = false;
                    MessageBox.Show("Records saved.");
                }
                catch (Exception ex) when (IsFileError(ex))
                {
                    MessageBox.Show("Could not save records: " + ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Student records (*.xml)|*.xml", CheckFileExists = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                if ((students.Count > 0 || hasUnsavedChanges) && MessageBox.Show("Replace the current records? Unsaved changes will be lost.",
                    "Confirm load", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                try
                {
                    var loaded = StudentRecords.Load(dialog.FileName);
                    students = loaded;
                    hasUnsavedChanges = false;
                    RefreshData();
                }
                catch (Exception ex) when (IsFileError(ex))
                {
                    MessageBox.Show("Could not load records: " + ex.Message, "Load failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static bool IsFileError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException ||
                ex is ArgumentException || ex is InvalidOperationException || ex is XmlException ||
                ex is NotSupportedException;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
