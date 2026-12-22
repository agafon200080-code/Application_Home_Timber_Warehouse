using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Application_Home_Timber_Warehouse
{
    public partial class Species : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        public int CurrentId { get; set; }
        public Species()
        {
            InitializeComponent();
            this.Load += Species_Load;
        }

        private void Species_Load(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true; // Блокируем поле ID

            if (CurrentId > 0)
            {
                LoadSpeciesData();
                this.Text = "Редактирование породы";
            }
            else
            {
                this.Text = "Добавление новой породы";
            }
        }

        // 2. Метод загрузки данных конкретной породы
        private void LoadSpeciesData()
        {
            string query = "SELECT id_species, name, description FROM species WHERE id_species = @id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", CurrentId);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        textBox1.Text = reader["id_species"].ToString();
                        textBox2.Text = reader["name"].ToString();
                        textBox3.Text = reader["description"] != DBNull.Value ? reader["description"].ToString() : "";
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CurrentId == 0)
            {
                MessageBox.Show("Сначала добавьте запись или выберите существующую.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE species SET name = @name, description = @description WHERE id_species = @id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", textBox2.Text);
                    command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(textBox3.Text) ? (object)DBNull.Value : textBox3.Text);
                    command.Parameters.AddWithValue("@id", CurrentId);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Порода успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CurrentId == 0) return;

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту породу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM species WHERE id_species = @id";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", CurrentId);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Порода удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении (возможно, порода используется в лесоматериалах): " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (CurrentId != 0)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                CurrentId = 0;
                this.Text = "Добавление новой породы";
                textBox2.Focus();
                return;
            }

            // Если CurrentId == 0, значит сохраняем новую запись (INSERT)
            string query = "INSERT INTO species (name, description) VALUES (@name, @description)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", textBox2.Text);
                    command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(textBox3.Text) ? (object)DBNull.Value : textBox3.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Порода успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    
    }
}
