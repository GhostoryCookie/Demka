using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemkaEx.Forms
{
    public partial class AuthForm : Form
    {
        int attempts = 3;
        bool is_admin;
        public AuthForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textLogin.Text) || string.IsNullOrEmpty(textPwd.Text))
                    throw new Exception("Заполните все поля!");

                var user = context.Users.FirstOrDefault(u => u.Login == textLogin.Text);

                if (user == null)
                    throw new Exception("Неверный логин!");

                if (user.IsBlocked)
                    throw new Exception("Вы заблокированы! Обратитесь к администратору!");

                is_admin = user.IsAdmin;
                Login();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public bool SendRole() => is_admin;

        private void Login()
        {

        }
    }
}
