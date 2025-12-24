using SchoolApp.DAL;
using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab08
{
    public partial class frmStudent : Form
    {
        SchoolContext db = new SchoolContext();
        List<Student> students;
        int currentIndex = 0;
        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            cboMajor.Items.AddRange(new string[] { "CNTT", "Kinh tế", "Cơ khí", "Điện tử" });
            LoadData();
        }

        void LoadData()
        {
            students = db.Students.ToList();
            dgvStudents.DataSource = students;
            if (students.Count > 0)
                ShowStudent(0);
        }

        void ShowStudent(int index)
        {
            if (index < 0 || index >= students.Count) return;

            txtFullName.Text = students[index].FullName;
            txtAge.Text = students[index].Age.ToString();
            cboMajor.Text = students[index].Major;
            currentIndex = index;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Student s = new Student
            {
                FullName = txtFullName.Text,
                Age = int.Parse(txtAge.Text),
                Major = cboMajor.Text
            };

            db.Students.Add(s);
            db.SaveChanges();
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (students.Count == 0) return;

            Student s = students[currentIndex];
            db.Students.Remove(s);
            db.SaveChanges();
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Student s = students[currentIndex];
            s.FullName = txtFullName.Text;
            s.Age = int.Parse(txtAge.Text);
            s.Major = cboMajor.Text;

            db.SaveChanges();
            LoadData();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
                ShowStudent(currentIndex - 1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < students.Count - 1)
                ShowStudent(currentIndex + 1);
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowStudent(e.RowIndex);
        }
    }
}
