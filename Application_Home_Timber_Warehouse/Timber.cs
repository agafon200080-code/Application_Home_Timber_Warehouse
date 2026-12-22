using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Application_Home_Timber_Warehouse
{
    public partial class Timber : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        public int CurrentId { get; set; }
        public Timber()
        {
            InitializeComponent();
        }
        
        private void Timber_Load(object sender, EventArgs e)
        {
            LoadComboBoxData(comboBox1, "SELECT id_species, name FROM species", "id_species", "name");
            LoadComboBoxData(comboBox2, "SELECT id_sort, name FROM sort", "id_sort", "name");

            textBox1.ReadOnly = true;

            if (CurrentId > 0)
            {
                LoadTimberData();
                this.Text = "Редактирование лесоматериала";
            }
            else
            {
                textBox1.ReadOnly = true;
                this.Text = "Добавление лесоматериала";
            }
        }

        private void LoadComboBoxData(ComboBox comboBox, string query, string valueMember, string displayMember)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    comboBox.DataSource = table;
                    comboBox.ValueMember = valueMember;
                    comboBox.DisplayMember = displayMember;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки списков: " + ex.Message);
                }
            }
        }

        private void LoadTimberData()
        {
            string query = @"SELECT id_timber, category, id_species, id_sort, 
                                    name, length, width, thickness, diameter, flag_delete
                             FROM timber WHERE id_timber = @id";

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
                        textBox1.Text = reader["id_timber"].ToString();
                        textBox2.Text = reader["category"].ToString();
                        textBox3.Text = reader["name"].ToString();

                        if (reader["id_species"] != DBNull.Value)
                            comboBox1.SelectedValue = reader["id_species"];
                        if (reader["id_sort"] != DBNull.Value)
                            comboBox2.SelectedValue = reader["id_sort"];

                        textBox4.Text = reader["length"] != DBNull.Value ? reader["length"].ToString() : "";
                        textBox5.Text = reader["width"] != DBNull.Value ? reader["width"].ToString() : "";
                        textBox6.Text = reader["thickness"] != DBNull.Value ? reader["thickness"].ToString() : "";
                        textBox7.Text = reader["diameter"] != DBNull.Value ? reader["diameter"].ToString() : "";

                        checkBox1.Checked = Convert.ToBoolean(reader["flag_delete"]);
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
                MessageBox.Show("Сначала добавьте запись или выберите существующую для редактирования.",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- ЛОГИКА ОБНОВЛЕНИЯ (UPDATE) ---
            string query = @"UPDATE timber 
                     SET category = @category, id_species = @species, id_sort = @sort, name = @name, 
                         length = @length, width = @width, thickness = @thickness, diameter = @diameter, flag_delete = @flag 
                     WHERE id_timber = @id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@category", textBox2.Text);
                    command.Parameters.AddWithValue("@name", textBox3.Text);
                    command.Parameters.AddWithValue("@species", comboBox1.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@sort", comboBox2.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@length", string.IsNullOrWhiteSpace(textBox4.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox4.Text));
                    command.Parameters.AddWithValue("@width", string.IsNullOrWhiteSpace(textBox5.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox5.Text));
                    command.Parameters.AddWithValue("@thickness", string.IsNullOrWhiteSpace(textBox6.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox6.Text));
                    command.Parameters.AddWithValue("@diameter", string.IsNullOrWhiteSpace(textBox7.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox7.Text));
                    command.Parameters.AddWithValue("@flag", checkBox1.Checked);

                    command.Parameters.AddWithValue("@id", CurrentId); // Передаем ID

                    command.ExecuteNonQuery();

                    MessageBox.Show("Изменение прошло успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить лесоматериал?",
                                                  "Подтверждение",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "UPDATE timber SET flag_delete = 1 WHERE id_timber = @id";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", textBox1.Text);

                        command.ExecuteNonQuery();

                        MessageBox.Show("Запись успешно удалена!", "Статус удаления", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
                if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
                checkBox1.Checked = false;

                CurrentId = 0; 
                this.Text = "Добавление нового лесоматериала";
                textBox2.Focus();
                return; 
            }

            string query = @"INSERT INTO timber (category, id_species, id_sort, name, length, width, thickness, diameter, flag_delete) 
                     VALUES (@category, @species, @sort, @name, @length, @width, @thickness, @diameter, @flag)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@category", textBox2.Text);
                    command.Parameters.AddWithValue("@name", textBox3.Text);
                    command.Parameters.AddWithValue("@species", comboBox1.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@sort", comboBox2.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@length", string.IsNullOrWhiteSpace(textBox4.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox4.Text));
                    command.Parameters.AddWithValue("@width", string.IsNullOrWhiteSpace(textBox5.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox5.Text));
                    command.Parameters.AddWithValue("@thickness", string.IsNullOrWhiteSpace(textBox6.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox6.Text));
                    command.Parameters.AddWithValue("@diameter", string.IsNullOrWhiteSpace(textBox7.Text) ? (object)DBNull.Value : Convert.ToDecimal(textBox7.Text));
                    command.Parameters.AddWithValue("@flag", checkBox1.Checked);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
