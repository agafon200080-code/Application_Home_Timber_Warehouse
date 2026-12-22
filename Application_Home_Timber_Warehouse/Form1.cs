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
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";

        public string CurrentUserLogin { get; set; }


        public Form1()
        {
            InitializeComponent();
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (CurrentUserLogin != "admin_login")
            {
                поставкаToolStripMenuItem.Visible = false;
                лесоматериалыToolStripMenuItem.Visible=false;
                породаToolStripMenuItem.Visible = false;
                складToolStripMenuItem.Visible = false;
                представлениеToolStripMenuItem.Visible = false;
            }
        }

        private void поставкаToolStripMenuItem_Click(object sender, EventArgs e)
        {

            string query = "SELECT id_timber, category, sp.name AS species, s.name AS sort," +
                " t.name AS timber_name, t.length, t.width, t.thickness, t.diameter, t.flag_delete" +
                " FROM timber t JOIN sort s ON t.id_sort=s.id_sort JOIN species sp ON t.id_species = sp.id_species";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Открываем соединение
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    // Привязываем данные
                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    // Настраиваем вид
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    // Переименовываем заголовки, чтобы было красиво
                    if (dataGridView1.Columns.Contains("id_timber")) dataGridView1.Columns["id_timber"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("category")) dataGridView1.Columns["category"].HeaderText = "Категория";
                    if (dataGridView1.Columns.Contains("species")) dataGridView1.Columns["species"].HeaderText = "Порода";
                    if (dataGridView1.Columns.Contains("sort")) dataGridView1.Columns["sort"].HeaderText = "Сорт";
                    if (dataGridView1.Columns.Contains("timber_name")) dataGridView1.Columns["timber_name"].HeaderText = "Название";
                    if (dataGridView1.Columns.Contains("length")) dataGridView1.Columns["length"].HeaderText = "Длина (м)";
                    if (dataGridView1.Columns.Contains("width")) dataGridView1.Columns["width"].HeaderText = "Ширина (м)";
                    if (dataGridView1.Columns.Contains("thickness")) dataGridView1.Columns["thickness"].HeaderText = "Толщина (м)";
                    if (dataGridView1.Columns.Contains("diameter")) dataGridView1.Columns["diameter"].HeaderText = "Диаметр (м)";
                    if (dataGridView1.Columns.Contains("flag_delete")) dataGridView1.Columns["flag_delete"].HeaderText = "Статус удаления";

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке данных! " + ex.Message);
                }
            }

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dataGridView1.Columns.Contains("id_sort"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_sort"].Value);

                    Sort editForm = new Sort();
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        лесоматериалыToolStripMenuItem_Click(null, null);
                    }
                }

                else if (dataGridView1.Columns.Contains("id_timber"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_timber"].Value);

                    Timber editForm = new Timber();
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        поставкаToolStripMenuItem_Click(null, null);
                    }
                }
                else if (dataGridView1.Columns.Contains("id_species"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_species"].Value);

                    Species editForm = new Species(); // Вызываем форму Породы
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        породаToolStripMenuItem_Click(null, null); // Обновляем таблицу пород
                    }
                }
                else if (dataGridView1.Columns.Contains("id_warehouse"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_warehouse"].Value);

                    Warehouse editForm = new Warehouse();
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        складToolStripMenuItem_Click(null, null); // Обновляем таблицу складов
                    }
                }
                else if (dataGridView1.Columns.Contains("id_supply"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_supply"].Value);

                    Supply editForm = new Supply();
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        поставкиToolStripMenuItem_Click(null, null); // Обновляем таблицу после закрытия
                    }
                }
                else if (dataGridView1.Columns.Contains("id_consumption"))
                {
                    int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_consumption"].Value);

                    Consumption editForm = new Consumption();
                    editForm.CurrentId = selectedId;

                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        расходыToolStripMenuItem_Click(null, null); // Обновляем таблицу
                    }
                }

            }
        }

        private void скалярнаяФункцияToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Timber addForm = new Timber();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                поставкаToolStripMenuItem_Click(null, null);
            }
        }

        private void лесоматериалыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_sort, name, description FROM sort";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    if (dataGridView1.Columns.Contains("id_sort")) dataGridView1.Columns["id_sort"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("name")) dataGridView1.Columns["name"].HeaderText = "Название сорта";
                    if (dataGridView1.Columns.Contains("description")) dataGridView1.Columns["description"].HeaderText = "Описание";

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке сортов! " + ex.Message);
                }
            }
        }

        private void добавитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Sort form = new Sort();

            if (form.ShowDialog() == DialogResult.OK)
            {
                лесоматериалыToolStripMenuItem_Click(null, null);
            }
        }

        private void породаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_species, name, description FROM species";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    if (dataGridView1.Columns.Contains("id_species")) dataGridView1.Columns["id_species"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("name")) dataGridView1.Columns["name"].HeaderText = "Название породы";
                    if (dataGridView1.Columns.Contains("description")) dataGridView1.Columns["description"].HeaderText = "Описание породы";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке пород! " + ex.Message);
                }
            }
        }

        private void добавитьToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Species addForm = new Species();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                породаToolStripMenuItem_Click(null, null);
            }
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_warehouse, name, location FROM warehouse";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    if (dataGridView1.Columns.Contains("id_warehouse")) dataGridView1.Columns["id_warehouse"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("name")) dataGridView1.Columns["name"].HeaderText = "Название склада";
                    if (dataGridView1.Columns.Contains("location")) dataGridView1.Columns["location"].HeaderText = "Местоположение";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке складов! " + ex.Message);
                }
            }
        }

        private void добавитьToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Warehouse addForm = new Warehouse();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                складToolStripMenuItem_Click(null, null);
            }
        }

        private void поставкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_supply, date_time FROM supply";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    // Привязываем данные
                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    // Настраиваем вид
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    // Переименовываем заголовки
                    if (dataGridView1.Columns.Contains("id_supply")) dataGridView1.Columns["id_supply"].HeaderText = "ID поставки";
                    if (dataGridView1.Columns.Contains("date_time")) dataGridView1.Columns["date_time"].HeaderText = "Дата и время поставки";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке поставок! " + ex.Message);
                }
            }
        }

        private void добавитьToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            
            Supply addForm = new Supply();

            
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // Обновляем таблицу поставок в главном окне
                поставкиToolStripMenuItem_Click(null, null);
            }
        }

        private void расходыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_consumption, date_time, purpose_use FROM consumption ORDER BY id_consumption ASC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    if (dataGridView1.Columns.Contains("id_consumption")) dataGridView1.Columns["id_consumption"].HeaderText = "ID расхода";
                    if (dataGridView1.Columns.Contains("date_time")) dataGridView1.Columns["date_time"].HeaderText = "Дата и время";
                    if (dataGridView1.Columns.Contains("purpose_use")) dataGridView1.Columns["purpose_use"].HeaderText = "Цель расхода";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке расходов! " + ex.Message);
                }
            }
        }

        private void добавитьToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Consumption addForm = new Consumption();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                расходыToolStripMenuItem_Click(null, null);
            }
        }

        private void скалярнаяФцнкцияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = @"
        SELECT 
            w.name AS [Название склада], 
            t.category AS [Категория лесоматериала],
            t.name AS [Название лесоматериала], 
            t.length AS [Длина], 
            t.width AS [Ширина], 
            t.thickness AS [Толщина], 
            t.diameter AS [Диаметр], 
            wt.quantity AS [Количество],
            dbo.search_cube_warehouse(t.length, t.width, t.thickness, t.diameter, wt.quantity) AS [Общий объем (м3)]
        FROM timber t 
        JOIN warehouse_timber wt ON t.id_timber = wt.id_timber 
        JOIN warehouse w ON wt.id_warehouse = w.id_warehouse";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    // Привязываем данные к таблице
                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    // Настраиваем внешний вид
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при вызове скалярной функции: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void табличнаяФункцияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Table_Function form = new Table_Function();

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.DataSource = form.ResultTable;
                dataGridView1.Visible = true;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                dataGridView1.ReadOnly = true;

                if (form.ResultTable == null || form.ResultTable.Rows.Count == 0)
                {
                    MessageBox.Show("За выбранную дату поставок не найдено.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void хранимаяПроцедураToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Add_Supply form = new Add_Supply();
            form.ShowDialog();
        }

        private void представлениеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM show_supply_supply_timber";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке представления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void журналТранзакцийToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string query = "SELECT id_log, name_table, action_type, change_date_time, description FROM log ORDER BY id_log DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.Visible = true;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;

                    // Переименовываем заголовки на русские для красоты
                    if (dataGridView1.Columns.Contains("id_log")) dataGridView1.Columns["id_log"].HeaderText = "ID записи";
                    if (dataGridView1.Columns.Contains("name_table")) dataGridView1.Columns["name_table"].HeaderText = "Таблица";
                    if (dataGridView1.Columns.Contains("action_type")) dataGridView1.Columns["action_type"].HeaderText = "Действие";
                    if (dataGridView1.Columns.Contains("change_date_time")) dataGridView1.Columns["change_date_time"].HeaderText = "Дата изменения";
                    if (dataGridView1.Columns.Contains("description")) dataGridView1.Columns["description"].HeaderText = "Описание";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке журнала: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
