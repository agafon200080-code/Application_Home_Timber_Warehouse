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
    public partial class Warehouse : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        public int CurrentId { get; set; }
        public Warehouse()
        {
            InitializeComponent();
            this.Load += Warehouse_Load;
        }

        private void Warehouse_Load(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true; 

            if (CurrentId > 0)
            {
                LoadWarehouseData();
                this.Text = "Редактирование склада";
            }
            else
            {
                this.Text = "Добавление нового склада";
            }
        }

        private void LoadWarehouseData()
        {
            string query = "SELECT id_warehouse, name, location FROM warehouse WHERE id_warehouse = @id";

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
                        textBox1.Text = reader["id_warehouse"].ToString();
                        textBox2.Text = reader["name"].ToString();
                        textBox3.Text = reader["location"] != DBNull.Value ? reader["location"].ToString() : "";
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

            string query = "UPDATE warehouse SET name = @name, location = @location WHERE id_warehouse = @id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", textBox2.Text);
                    command.Parameters.AddWithValue("@location", string.IsNullOrWhiteSpace(textBox3.Text) ? (object)DBNull.Value : textBox3.Text);
                    command.Parameters.AddWithValue("@id", CurrentId);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Склад успешно изменен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот склад?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM warehouse WHERE id_warehouse = @id";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", CurrentId);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Склад удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                this.Text = "Добавление нового склада";
                textBox2.Focus();
                return;
            }

            string query = "INSERT INTO warehouse (name, location) VALUES (@name, @location)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", textBox2.Text);
                    command.Parameters.AddWithValue("@location", string.IsNullOrWhiteSpace(textBox3.Text) ? (object)DBNull.Value : textBox3.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Склад успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
