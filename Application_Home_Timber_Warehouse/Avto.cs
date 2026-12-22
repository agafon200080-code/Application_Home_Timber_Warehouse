using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Application_Home_Timber_Warehouse
{
    public partial class Avto : Form
    {
        public Avto()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string userConnectionString = $@"Data Source=(local);Initial Catalog=home_timber_warehouse;User ID={login};Password={password};";

            using (System.Data.SqlClient.SqlConnection connection = new System.Data.SqlClient.SqlConnection(userConnectionString))
            {
                try
                {
                   
                    connection.Open();

                    MessageBox.Show("Вы успешно вошли как: " + login, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form1 mainForm = new Form1();

                    mainForm.CurrentUserLogin = login;

                    mainForm.Show();
                    this.Hide(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка авторизации. Проверьте логин и пароль.\n\nДетали: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
