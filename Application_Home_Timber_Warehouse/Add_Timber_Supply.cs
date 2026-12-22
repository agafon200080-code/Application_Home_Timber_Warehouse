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
    public partial class Add_Timber_Supply : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";

        private int _selectedId = 0;
        private string _selectedName = "";
        private string _baseLabelText = "Выбран лесоматериал с ID: ";

        public int SelectedTimberId { get; private set; }
        public string SelectedTimberName { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal Cost { get; private set; }

        public Add_Timber_Supply()
        {
            InitializeComponent();
            this.Load += Add_Timber_Supply_Load;
        }

        private void Add_Timber_Supply_Load(object sender, EventArgs e)
        {

            string query = @"
        SELECT 
            t.id_timber, 
            t.name, 
            t.category, 
            t.length, 
            t.width, 
            t.thickness, 
            t.diameter,
            sp.name AS species, 
            s.name AS sort
        FROM timber t
        LEFT JOIN species sp ON t.id_species = sp.id_species
        LEFT JOIN sort s ON t.id_sort = s.id_sort";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; // Чтобы все влезло
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                   
                    if (dataGridView1.Columns.Contains("id_timber")) dataGridView1.Columns["id_timber"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("name")) dataGridView1.Columns["name"].HeaderText = "Название";
                    if (dataGridView1.Columns.Contains("category")) dataGridView1.Columns["category"].HeaderText = "Категория";
                    if (dataGridView1.Columns.Contains("length")) dataGridView1.Columns["length"].HeaderText = "Длина (м)";
                    if (dataGridView1.Columns.Contains("width")) dataGridView1.Columns["width"].HeaderText = "Ширина (м)";
                    if (dataGridView1.Columns.Contains("thickness")) dataGridView1.Columns["thickness"].HeaderText = "Толщина (м)";
                    if (dataGridView1.Columns.Contains("diameter")) dataGridView1.Columns["diameter"].HeaderText = "Диаметр (м)";
                    if (dataGridView1.Columns.Contains("species")) dataGridView1.Columns["species"].HeaderText = "Порода";
                    if (dataGridView1.Columns.Contains("sort")) dataGridView1.Columns["sort"].HeaderText = "Сорт";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки списка: " + ex.Message);
                }
            }


        }

        private void dataGridViewTimber_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_timber"].Value);
                _selectedName = dataGridView1.Rows[e.RowIndex].Cells["name"].Value.ToString();
                label2.Text = _baseLabelText + _selectedId.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Выберите лесоматериал в таблице!", "Внимание");
                return;
            }

            SelectedTimberId = _selectedId;
            SelectedTimberName = _selectedName;
            Quantity = numericUpDown1.Value;
            Cost = numericUpDown2.Value;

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
