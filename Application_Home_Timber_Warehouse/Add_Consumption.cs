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

    public partial class Add_Consumption : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";

        private int _selectedWarehouseTimberId = 0;
        private string _selectedTimberName = "";
        private string _baseLabelText = "Выбран лесоматериал с ID: ";
        public int SelectedWarehouseTimberId { get; private set; }
        public string SelectedTimberName { get; private set; }
        public decimal Quantity { get; private set; }

        public Add_Consumption()
        {
            InitializeComponent();
            this.Load += Add_Consumption_Load;
        }

        private void Add_Consumption_Load(object sender, EventArgs e)
        {
            // Загружаем список складов в ComboBox
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT id_warehouse, name FROM warehouse ORDER BY id_warehouse ASC", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    comboBox1.DataSource = table;
                    comboBox1.ValueMember = "id_warehouse";
                    comboBox1.DisplayMember = "name";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки складов: " + ex.Message);
                }
            }
        }

        // Событие: При выборе склада загружаем материалы, которые на нем есть
        private void comboBoxWarehouse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null) return;
            if (!int.TryParse(comboBox1.SelectedValue.ToString(), out int selectedWarehouseId)) return;

            // РАСШИРЕННЫЙ ЗАПРОС: Берем все характеристики + остаток
            string query = @"
        SELECT 
            wt.id_warehouse_timber, 
            t.name AS timber_name, 
            t.category, 
            t.length, 
            t.width, 
            t.thickness, 
            t.diameter,
            sp.name AS species, 
            s.name AS sort,
            wt.quantity AS stock_quantity 
        FROM warehouse_timber wt
        JOIN timber t ON wt.id_timber = t.id_timber
        LEFT JOIN species sp ON t.id_species = sp.id_species
        LEFT JOIN sort s ON t.id_sort = s.id_sort
        WHERE wt.id_warehouse = @warehouseId AND wt.quantity > 0";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@warehouseId", selectedWarehouseId);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    // Настройка внешнего вида
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    // Скрываем технический ID
                    if (dataGridView1.Columns.Contains("id_warehouse_timber"))
                        dataGridView1.Columns["id_warehouse_timber"].Visible = false;

                    // Переименовываем заголовки для красоты
                    if (dataGridView1.Columns.Contains("timber_name")) dataGridView1.Columns["timber_name"].HeaderText = "Название";
                    if (dataGridView1.Columns.Contains("category")) dataGridView1.Columns["category"].HeaderText = "Категория";
                    if (dataGridView1.Columns.Contains("length")) dataGridView1.Columns["length"].HeaderText = "Длина (м)";
                    if (dataGridView1.Columns.Contains("width")) dataGridView1.Columns["width"].HeaderText = "Ширина (м)";
                    if (dataGridView1.Columns.Contains("thickness")) dataGridView1.Columns["thickness"].HeaderText = "Толщина (м)";
                    if (dataGridView1.Columns.Contains("diameter")) dataGridView1.Columns["diameter"].HeaderText = "Диаметр (м)";
                    if (dataGridView1.Columns.Contains("species")) dataGridView1.Columns["species"].HeaderText = "Порода";
                    if (dataGridView1.Columns.Contains("sort")) dataGridView1.Columns["sort"].HeaderText = "Сорт";
                    if (dataGridView1.Columns.Contains("stock_quantity")) dataGridView1.Columns["stock_quantity"].HeaderText = "Остаток";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки материалов: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedWarehouseTimberId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_warehouse_timber"].Value);
                _selectedTimberName = dataGridView1.Rows[e.RowIndex].Cells["timber_name"].Value.ToString();

                // Выводим ID в метку
                label2.Text = _baseLabelText + _selectedWarehouseTimberId.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_selectedWarehouseTimberId == 0)
            {
                MessageBox.Show("Выберите лесоматериал в таблице!", "Внимание");
                return;
            }

            // Передаем данные в свойства
            SelectedWarehouseTimberId = _selectedWarehouseTimberId;
            SelectedTimberName = _selectedTimberName;
            Quantity = numericUpDown1.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
