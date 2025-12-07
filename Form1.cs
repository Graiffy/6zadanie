using NLog;
using System;
using System.IO;
using System.Windows.Forms;

namespace _6zadanie
{
    public partial class Form1 : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        public Form1()
        {
            InitializeComponent();

            // nlog
            var config = new NLog.Config.LoggingConfiguration();
            var logfile = new NLog.Targets.FileTarget("logfile")
            {
                FileName = "logs/file.log",
                Layout = "${time} ${level} ${message}"
            };
            config.AddRule(LogLevel.Info, LogLevel.Fatal, logfile);
            LogManager.Configuration = config;
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;
            string data = txtData.Text;

            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Введите путь к файлу", "Ошибка");
                return;
            }

            try
            {
                File.WriteAllText(path, data);
                MessageBox.Show("Файл записан успешно", "Успех");
                logger.Info("Файл записан успешно");
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("Папка не найдена", "Ошибка");
                logger.Error($"Папка не найдена: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Нет доступа к файлу", "Ошибка");
                logger.Error($"Нет доступа к файлу: {ex.Message}");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Ошибка файла: {ex.Message}", "Ошибка");
                logger.Error($"Ошибка файла: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
                logger.Error($"Ошибка: {ex.Message}");
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    saveDialog.FilterIndex = 1;
                    saveDialog.RestoreDirectory = true;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        txtPath.Text = saveDialog.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
                logger.Error($"Ошибка выбора файла: {ex.Message}");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}