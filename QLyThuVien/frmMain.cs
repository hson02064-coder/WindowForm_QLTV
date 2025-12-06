using System;
using System.Windows.Forms;

namespace QLyThuVien
{
    public partial class frmMain : Form
    {
        private Form currentForm = null;

        public frmMain()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            btnBooks.Click += (s, e) => OpenChild(new BooksForm());
            btnReaders.Click += (s, e) => OpenChild(new ReadersForm());
            btnLoans.Click += (s, e) => OpenChild(new LoansForm());
            btnReports.Click += (s, e) => OpenChild(new ReportsForm());
        }

        private void OpenChild(Form child)
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm = null;
            }

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            panelMain.Controls.Clear();
            panelMain.Controls.Add(child);

            currentForm = child;
            child.Show();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {

        }
    }
}
