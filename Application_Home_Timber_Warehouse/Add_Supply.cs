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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Application_Home_Timber_Warehouse
{
    public partial class Add_Supply : Form
    {
        string connectionString = @"Data Source=(local);Initial Catalog=home_timber_warehouse;Integrated Security=True;";
        private int _selectedTimberId = 0;
        public Add_Supply()
        {
            InitializeComponent();
            this.Load += Add_Supply_Load;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }
        private void Add_Supply_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT id_timber, name, category FROM timber", connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    if (dataGridView1.Columns.Contains("id_timber")) dataGridView1.Columns["id_timber"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("name")) dataGridView1.Columns["name"].HeaderText = "Название";
                    if (dataGridView1.Columns.Contains("category")) dataGridView1.Columns["category"].HeaderText = "Категория";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки списка: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedTimberId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id_timber"].Value);
                label3.Text = "Лесоматериал выбран с ID: " + _selectedTimberId;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_selectedTimberId == 0)
            {
                MessageBox.Show("Сначала выберите лесоматериал в таблице (кликните по строке)!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Берем данные из NumericUpDown
            int quantity = (int)numericUpDown1.Value; 
            decimal cost = numericUpDown2.Value;      

            string procedureMessages = "";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    connection.InfoMessage += (s, ev) =>
                    {
                        foreach (SqlError error in ev.Errors)
                        {
                            procedureMessages += error.Message + "\n";
                        }
                    };

                  
                    SqlCommand command = new SqlCommand("add_supply_timber", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@date_time", dateTimePicker1.Value);
                    command.Parameters.AddWithValue("@id_timber", _selectedTimberId);
                    command.Parameters.AddWithValue("@quantity", quantity);
                    command.Parameters.AddWithValue("@cost", cost);

                    command.ExecuteNonQuery();

                    if (string.IsNullOrWhiteSpace(procedureMessages))
                    {
                        procedureMessages = "Процедура выполнена!";
                    }

                    MessageBox.Show(procedureMessages, "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при выполнении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close(); 
        }
    }
}
