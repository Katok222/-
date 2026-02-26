using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace AutoPartsPurchase
{
    public partial class FormAddPart : Form
    {
        private string connectionString;
        private string dbPath;

        public FormAddPart()
        {
            InitializeComponent();
            SetupDatabaseConnection();
        }

        private void SetupDatabaseConnection()
        {
            try
            {
                // Определяем путь к базе в папке с EXE
                string exeFolder = Application.StartupPath;
                dbPath = Path.Combine(exeFolder, "AutoPartsDB.mdb");

                // Если база не существует, пробуем скопировать её из папки проекта
                string projectPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\");
                string projectDbPath = Path.Combine(projectPath, "AutoPartsDB.mdb");

                if (!File.Exists(dbPath))
                {
                    if (File.Exists(projectDbPath))
                    {
                        File.Copy(projectDbPath, dbPath, true);
                    }
                    else
                    {
                        MessageBox.Show($"Файл базы данных не найден.\nИщу здесь:\n{dbPath}\nИ в проекте:\n{projectDbPath}", "Ошибка");
                        return;
                    }
                }

                connectionString = $@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dbPath};";

                TestConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки подключения к базе: " + ex.Message, "Ошибка");
            }
        }

        private void TestConnection()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    //MessageBox.Show("Подключение к базе успешно!", "Успех"); // можно раскомментировать
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе: {ex.Message}", "Ошибка");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string partName = txtPartName.Text.Trim();

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            if (string.IsNullOrEmpty(partName))
            {
                MessageBox.Show("Введите название запчасти!");
                return;
            }

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO Parts ([PartName]) VALUES (@name)";
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", partName);
                        command.ExecuteNonQuery();
                    }

                }

                MessageBox.Show("Запчасть успешно добавлена!");
                txtPartName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении в базу данных: " + ex.Message);
            }
        }

        private void FormAddPart_Load(object sender, EventArgs e)
        {
            // Здесь можно добавить загрузку существующих деталей
        }
    }
}
