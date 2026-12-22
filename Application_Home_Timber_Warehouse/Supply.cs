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
    public partial class Supply : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        public int CurrentId { get; set; }

        public Supply()
        {
            InitializeComponent();
            this.Load += Supply_Load;
        }

        private void Supply_Load(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            if (CurrentId > 0)
            {
                this.Text = "Редактирование поставки №" + CurrentId;
                LoadSupplyData();
                SetupGridForEdit();
            }
            else
            {
                this.Text = "Новая поставка";
                dateTimePicker1.Value = DateTime.Now;
                SetupGridForNew();
            }
        }

        private void SetupGridForNew()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("id_timber", "id_timber");
            dataGridView1.Columns["id_timber"].Visible = false;

            DataGridViewComboBoxColumn combo = new DataGridViewComboBoxColumn();
            combo.Name = "timber_combo";
            combo.HeaderText = "Название материала";
            combo.DataSource = GetTimberList();
            combo.ValueMember = "id_timber";
            combo.DisplayMember = "name";
            combo.Width = 200;
            dataGridView1.Columns.Add(combo);

            dataGridView1.Columns.Add("quantity", "Количество");
            dataGridView1.Columns.Add("cost", "Стоимость");

            dataGridView1.Columns["cost"].DefaultCellStyle.Format = "N2";
        }

        private void SetupGridForEdit()
        {
           
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("id_timber", "id_timber");
            dataGridView1.Columns["id_timber"].Visible = false;

            dataGridView1.Columns.Add("timber_name", "Название");
 
            dataGridView1.Columns.Add("quantity", "Количество");

            dataGridView1.Columns.Add("cost", "Стоимость");
            dataGridView1.Columns["cost"].DefaultCellStyle.Format = "N2";

            string query = @"
        SELECT st.id_timber, t.name AS timber_name, st.quantity, st.cost 
        FROM supply_timber st 
        JOIN timber t ON st.id_timber = t.id_timber 
        WHERE st.id_supply = @id";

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
                            reader["id_timber"].ToString(),
                            reader["timber_name"].ToString(),
                            reader["quantity"].ToString(),
                            reader["cost"].ToString()
                        );
                    }
                    reader.Close();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
            }
        }

        private DataTable GetTimberList()
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT id_timber, name FROM timber", connection);
                adapter.Fill(table);
            }
            return table;
        }

        private void LoadSupplyData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT date_time FROM supply WHERE id_supply = @id", connection);
                    cmd.Parameters.AddWithValue("@id", CurrentId);
                    object result = cmd.ExecuteScalar();
                    if (result != null) dateTimePicker1.Value = Convert.ToDateTime(result);
                    textBox1.Text = CurrentId.ToString();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки даты: " + ex.Message); }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Add_Timber_Supply form = new Add_Timber_Supply();

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(form.SelectedTimberId, form.SelectedTimberName, form.Quantity, form.Cost);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CurrentId > 0)
            {
                CurrentId = 0;
                textBox1.Text = "";
                dateTimePicker1.Value = DateTime.Now;
                SetupGridForNew();
                this.Text = "Новая поставка";
                return;
            }

            // Если CurrentId == 0, значит мы заполнили данные и хотим СОХРАНИТЬ новую поставку
            string insertHeader = "INSERT INTO supply (date_time) OUTPUT INSERTED.id_supply VALUES (@date)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // 1. Создаем шапку
                    SqlCommand cmd = new SqlCommand(insertHeader, connection);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    CurrentId = (int)cmd.ExecuteScalar(); // Получаем новый ID
                    textBox1.Text = CurrentId.ToString();

                    // 2. Сохраняем товары
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["id_timber"].Value == null) continue; // Проверка, что товар выбран

                        int idTimber = Convert.ToInt32(row.Cells["id_timber"].Value);
                        decimal qty = 0;
                        decimal.TryParse(row.Cells["quantity"].Value?.ToString(), out qty);
                        decimal cost = 0;
                        decimal.TryParse(row.Cells["cost"].Value?.ToString(), out cost);

                        string insertDetail = "INSERT INTO supply_timber (quantity, cost, id_supply, id_timber) VALUES (@qty, @cost, @id_supply, @id_timber)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetail, connection);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@cost", cost);
                        cmdDetail.Parameters.AddWithValue("@id_supply", CurrentId);
                        cmdDetail.Parameters.AddWithValue("@id_timber", idTimber);
                        cmdDetail.ExecuteNonQuery();
                    }

                    MessageBox.Show("Поставка успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (CurrentId == 0)
            {
                MessageBox.Show("Сначала добавьте поставку, нажав кнопку 'Добавить'.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // 1. Обновляем шапку (дату)
                    string updateHeader = "UPDATE supply SET date_time = @date WHERE id_supply = @id";
                    SqlCommand cmd = new SqlCommand(updateHeader, connection);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@id", CurrentId);
                    cmd.ExecuteNonQuery();

                    // 2. Перезаписываем товары (удаляем старые)
                    SqlCommand cmdDelete = new SqlCommand("DELETE FROM supply_timber WHERE id_supply = @id", connection);
                    cmdDelete.Parameters.AddWithValue("@id", CurrentId);
                    cmdDelete.ExecuteNonQuery();

                    // 3. Вставляем новые товары из таблицы
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["id_timber"].Value == null) continue;

                        int idTimber = Convert.ToInt32(row.Cells["id_timber"].Value);
                        decimal qty = 0;
                        decimal.TryParse(row.Cells["quantity"].Value?.ToString(), out qty);
                        decimal cost = 0;
                        decimal.TryParse(row.Cells["cost"].Value?.ToString(), out cost);

                        string insertDetail = "INSERT INTO supply_timber (quantity, cost, id_supply, id_timber) VALUES (@qty, @cost, @id_supply, @id_timber)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetail, connection);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@cost", cost);
                        cmdDetail.Parameters.AddWithValue("@id_supply", CurrentId);
                        cmdDetail.Parameters.AddWithValue("@id_timber", idTimber);
                        cmdDetail.ExecuteNonQuery();
                    }

                    MessageBox.Show("Изменения в поставке сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (MessageBox.Show("Удалить поставку?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Сначала удаляем детали, потом шапку (или используем каскадное удаление)
                    SqlCommand cmd1 = new SqlCommand("DELETE FROM supply_timber WHERE id_supply = @id", connection);
                    cmd1.Parameters.AddWithValue("@id", CurrentId);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("DELETE FROM supply WHERE id_supply = @id", connection);
                    cmd2.Parameters.AddWithValue("@id", CurrentId);
                    cmd2.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back && dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Удалить выбранную строку из поставки?",
                                                      "Подтверждение",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                 
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                }
            }
        }
    }
}
