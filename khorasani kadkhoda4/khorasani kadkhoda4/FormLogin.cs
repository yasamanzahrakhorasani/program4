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
 
        public partial class FormLogin : Form
        {
            public FormLogin()
            {
                InitializeComponent();
            }

            private void btnLogin_Click(object sender, EventArgs e)
            {
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                if (! File.Exists("users.txt"))
                {
                    MessageBox.Show("فایل کاربران موجود نیست!");
                    return;
                }

                string[] lines = File.ReadAllLines("users.txt");
                bool found = false;
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts[0] == username && parts[1] == password)
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                    MessageBox.Show("ورود موفق!");
                else
                    MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.");
            }
        }
    }
