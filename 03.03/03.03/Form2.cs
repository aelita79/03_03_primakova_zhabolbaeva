using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._03
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; Sslmode=none";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM book";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable; 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
            private void button1_Click(object sender, EventArgs e)
        {
            Add addform = new Add();
            addform.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                
                int selectedRowIndex = dataGridView1.SelectedRows[0].Index;
                int bookId = Convert.ToInt32(dataGridView1.Rows[selectedRowIndex].Cells["idbook"].Value);

                
                var confirmResult = MessageBox.Show("Вы уверены, что хотите удалить эту книгу?",
                                                     "Подтверждение удаления",
                                                     MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; Sslmode=none";
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            connection.Open();
                            string query = "DELETE FROM book WHERE idbook = @idbook";
                            MySqlCommand command = new MySqlCommand(query, connection);
                            command.Parameters.AddWithValue("@idbook", bookId);
                            command.ExecuteNonQuery();

                            
                            LoadData();
                            MessageBox.Show("Книга успешно удалена.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите книгу для удаления.");
            }
        }

        private void button2_Click(object sender, EventArgs e)

        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowIndex = dataGridView1.SelectedRows[0].Index;
                int bookId = Convert.ToInt32(dataGridView1.Rows[selectedRowIndex].Cells["idbook"].Value);
                string name = dataGridView1.Rows[selectedRowIndex].Cells["name"].Value.ToString();
                string author = dataGridView1.Rows[selectedRowIndex].Cells["author_id"].Value.ToString(); 
                decimal price = Convert.ToDecimal(dataGridView1.Rows[selectedRowIndex].Cells["cena"].Value);

                
                Edit editForm = new Edit(bookId, name, author, price);
                editForm.ShowDialog();

                
                LoadData();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите книгу для редактирования.");
            }
        }

       

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
