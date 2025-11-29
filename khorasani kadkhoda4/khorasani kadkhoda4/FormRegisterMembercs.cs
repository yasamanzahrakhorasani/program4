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
    public partial class FormRegisterMembercs : Form
    {
        public FormRegisterMembercs()
        {
            InitializeComponent();
        }

        private void FormRegisterMembercs_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveMember_Click(object sender, EventArgs e)
        {
              File.AppendAllText("members.txt", $"{txtID.Text},{txtName.Text}\n\"); 

            MessageBox.Show("عضو ثبت شد!");
        
        }
    }
}
