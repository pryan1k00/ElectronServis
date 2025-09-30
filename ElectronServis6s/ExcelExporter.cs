using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace ElectronServis6s
{
    public static class ExcelExporter
    {
        public static void ExportToExcel<T>(IEnumerable<T> data, string fileName)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = fileName
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var properties = typeof(T).GetProperties();
                    var header = string.Join(";", properties.Select(p => p.Name));
                    var rows = data.Select(item => string.Join(";", properties.Select(p =>
                    {
                        var value = p.GetValue(item);
                        if (value == null) return "";

                        var stringValue = value.ToString();
                        if (stringValue.Contains(";") || stringValue.Contains("\"") || stringValue.Contains("\n"))
                        {
                            stringValue = stringValue.Replace("\"", "\"\"");
                            return $"\"{stringValue}\"";
                        }
                        return stringValue;
                    })));

                    var csvContent = header + Environment.NewLine + string.Join(Environment.NewLine, rows);

                    File.WriteAllText(saveFileDialog.FileName, csvContent, new UTF8Encoding(true));

                    MessageBox.Show("Данные успешно экспортированы!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}