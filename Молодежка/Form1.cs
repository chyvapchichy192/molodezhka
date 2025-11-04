using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Молодежка
{
    public partial class Form1 : Form
    {
        private OleDbConnection connection;

        public Form1()
        {
            InitializeComponent();

            string dbPath = Application.StartupPath + @"\МолодежныйЦентр.accdb";
            string connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
            connection = new OleDbConnection(connStr);
        }

        // Загрузка данных
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                string query = "SELECT Название, ДатаПроведения, Тип, МестоПроведения FROM Мероприятия;";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        // Добавление нового мероприятия
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string type = txtType.Text.Trim();
            string place = txtPlace.Text.Trim();
            DateTime date = dateTimePicker1.Value;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            string query = "INSERT INTO Мероприятия (Название, ДатаПроведения, МестоПроведения, Тип) VALUES (@name, @date, @place, @type)";
            OleDbCommand cmd = new OleDbCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@place", place);
            cmd.Parameters.AddWithValue("@type", type);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Мероприятие добавлено успешно!");
                btnLoad_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
