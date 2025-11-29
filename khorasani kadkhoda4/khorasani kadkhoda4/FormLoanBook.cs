using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace khorasani_kadkhoda4
{
    public partial class FormLoanBook : Form
    {
        public FormLoanBook()
        {
            InitializeComponent();
        }

       

        }
    }

        private void btnLoan_Click(object sender, EventArgs e)
        {
            File.AppendAllText("loans.txt", $"{txtMemberID.Text},{txtBookID.Text},{dtpStart.Value:yyyy-MM-dd},{dtpEnd.Value:yyyy-MM-dd}\n");
            MessageBox.Show("کتاب امانت داده شد!");
        }
    
