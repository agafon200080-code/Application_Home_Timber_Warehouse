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
    public partial class Consumption : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        public int CurrentId { get; set; }

        public Consumption()
        {
            InitializeComponent();
            this.Load += Consumption_Load;
        }

        private void Consumption_Load(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            if (CurrentId > 0)
            {
                this.Text = "Редактирование расхода №" + CurrentId;
                LoadConsumptionData();
                SetupGridForEdit();
            }
            else
            {
                this.Text = "Новый расход";
                dateTimePicker1.Value = DateTime.Now;
                SetupGridForNew();
            }
        }

        // --- НАСТРОЙКА ТАБЛИЦЫ ---
        private void SetupGridForNew()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("id_warehouse_timber", "id_warehouse_timber");
            dataGridView1.Columns["id_warehouse_timber"].Visible = false;

            dataGridView1.Columns.Add("timber_name", "Название");

            dataGridView1.Columns.Add("quantity", "Количество");

        }

        private void SetupGridForEdit()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("id_warehouse_timber", "id_warehouse_timber");
            dataGridView1.Columns["id_warehouse_timber"].Visible = false;
            dataGridView1.Columns.Add("timber_name", "Название");
            dataGridView1.Columns.Add("quantity", "Количество");
            dataGridView1.Columns["quantity"].DefaultCellStyle.Format = "N3";

            // Запрос, который достает списанные материалы для этого расхода
            string query = @"
                SELECT wt.id_warehouse_timber, t.name AS timber_name, wtc.quantity 
                FROM ware_tim_consump wtc
                JOIN warehouse_timber wt ON wtc.id_warehouse_timber = wt.id_warehouse_timber
                JOIN timber t ON wt.id_timber = t.id_timber
                WHERE wtc.id_consumption = @id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", CurrentId);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(
                            reader["id_warehouse_timber"].ToString(),
                            reader["timber_name"].ToString(),
                            reader["quantity"].ToString()
                        );
                    }
                    reader.Close();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки таблицы: " + ex.Message); }
            }
        }

        private void LoadConsumptionData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT date_time, purpose_use FROM consumption WHERE id_consumption = @id", connection);
                    cmd.Parameters.AddWithValue("@id", CurrentId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        textBox1.Text = CurrentId.ToString();
                        dateTimePicker1.Value = Convert.ToDateTime(reader["date_time"]);
                        textBox2.Text = reader["purpose_use"].ToString();
                    }
                    reader.Close();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки данных: " + ex.Message); }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (CurrentId == 0)
            {
                MessageBox.Show("Сначала добавьте расход, нажав кнопку 'Добавить'.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- ЛОГИКА ОБНОВЛЕНИЯ (UPDATE) ---
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Обновляем шапку
                    string updateHeader = "UPDATE consumption SET date_time = @date, purpose_use = @purpose WHERE id_consumption = @id";
                    SqlCommand cmd = new SqlCommand(updateHeader, connection);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@purpose", textBox2.Text);
                    cmd.Parameters.AddWithValue("@id", CurrentId);
                    cmd.ExecuteNonQuery();

                    // Перезаписываем товары (удаляем старые)
                    SqlCommand cmdDelete = new SqlCommand("DELETE FROM ware_tim_consump WHERE id_consumption = @id", connection);
                    cmdDelete.Parameters.AddWithValue("@id", CurrentId);
                    cmdDelete.ExecuteNonQuery();

                    // Вставляем новые
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["id_warehouse_timber"].Value == null) continue;

                        int idWt = Convert.ToInt32(row.Cells["id_warehouse_timber"].Value);
                        decimal qty = 0;
                        decimal.TryParse(row.Cells["quantity"].Value.ToString(), out qty);

                        string insertDetail = "INSERT INTO ware_tim_consump (quantity, id_warehouse_timber, id_consumption) VALUES (@qty, @id_wt, @id_c)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetail, connection);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@id_wt", idWt);
                        cmdDetail.Parameters.AddWithValue("@id_c", CurrentId);
                        cmdDetail.ExecuteNonQuery();
                    }

                    MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CurrentId > 0)
            {
                CurrentId = 0;
                textBox1.Text = "";
                textBox2.Text = "";
                dateTimePicker1.Value = DateTime.Now;
                SetupGridForNew();
                this.Text = "Новый расход";
                return; // Выходим, чтобы не сохранять прямо сейчас
            }

            // Если CurrentId == 0, значит мы ввели данные для нового расхода и хотим его сохранить!
            // --- ЛОГИКА СОХРАНЕНИЯ (INSERT) ---
            string query = "INSERT INTO consumption (date_time, purpose_use) OUTPUT INSERTED.id_consumption VALUES (@date, @purpose)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@purpose", textBox2.Text);

                    // Получаем новый ID
                    CurrentId = (int)cmd.ExecuteScalar();
                    textBox1.Text = CurrentId.ToString();

                    // Сохраняем табличную часть (товары)
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["id_warehouse_timber"].Value == null) continue;

                        int idWt = Convert.ToInt32(row.Cells["id_warehouse_timber"].Value);
                        decimal qty = 0;
                        decimal.TryParse(row.Cells["quantity"].Value.ToString(), out qty);

                        string insertDetail = "INSERT INTO ware_tim_consump (quantity, id_warehouse_timber, id_consumption) VALUES (@qty, @id_wt, @id_c)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetail, connection);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@id_wt", idWt);
                        cmdDetail.Parameters.AddWithValue("@id_c", CurrentId);
                        cmdDetail.ExecuteNonQuery();
                    }

                    MessageBox.Show("Расход успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CurrentId == 0) return;
            if (MessageBox.Show("Удалить расход?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd1 = new SqlCommand("DELETE FROM ware_tim_consump WHERE id_consumption = @id", connection);
                    cmd1.Parameters.AddWithValue("@id", CurrentId);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("DELETE FROM consumption WHERE id_consumption = @id", connection);
                    cmd2.Parameters.AddWithValue("@id", CurrentId);
                    cmd2.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Add_Consumption form = new Add_Consumption();

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(form.SelectedWarehouseTimberId, form.SelectedTimberName, form.Quantity);
            }
        }
    }
}
