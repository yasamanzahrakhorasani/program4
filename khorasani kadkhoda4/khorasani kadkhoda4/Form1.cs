using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace khorasani_kadkhoda4

{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.MdiParent = this; 
            loginForm.Show();
        }

        private void btnRegisterMember_Click(object sender, EventArgs e)
        {
            FormRegisterMembercs memberForm = new FormRegisterMembercs();
            memberForm.MdiParent = this;
            memberForm.Show();
        }

        private void btnRegisterBook_Click(object sender, EventArgs e)
        {
            FormRegisterBook bookForm = new FormRegisterBook();
            bookForm.MdiParent = this;
            bookForm.Show();
        }

        private void btnLoanBook_Click(object sender, EventArgs e)
        {
            FormLoanBook loanForm = new FormLoanBook();
            loanForm.MdiParent = this;
            loanForm.Show();
        }

        private void btnlogin_Click_1(object sender, EventArgs e)
        { }
   
    
        private void btnLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.MdiParent = this; // فرم داخل MDI باز شود
            loginForm.Show();
        }

        private void btnRegisterMember_Click(object sender, EventArgs e)
        {
            FormRegisterMembercs memberForm = new FormRegisterMembercs();
            memberForm.MdiParent = this;
            memberForm.Show();
        }

        private void btnRegisterBook_Click(object sender, EventArgs e)
        {
            FormRegisterBook bookForm = new FormRegisterBook();
            bookForm.MdiParent = this;
            bookForm.Show();
        }

        private void btnLoanBook_Click(object sender, EventArgs e)
        {
            FormLoanBook loanForm = new FormLoanBook();
            loanForm.MdiParent = this;
            loanForm.Show();
        }
    }
}

