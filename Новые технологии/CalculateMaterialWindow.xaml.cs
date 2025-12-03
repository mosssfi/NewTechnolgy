using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Новые_технологии
{
    public partial class CalculateMaterialWindow : Window
    {
        NewTechnologyEntities db = new NewTechnologyEntities();

        public CalculateMaterialWindow()
        {
            InitializeComponent();

            //загрузка типа продукции
            ProductTypeBox.ItemsSource = db.Product_types.ToList();
            ProductTypeBox.DisplayMemberPath = "Name";
            ProductTypeBox.SelectedValuePath = "Id";

            //загрузка типа материала
            MaterialTypeBox.ItemsSource = db.Material_types.ToList();
            MaterialTypeBox.DisplayMemberPath = "Name";
            MaterialTypeBox.SelectedValuePath = "Id";
        }

        //кнопка рассчитать
        private void button_Calculate_Click(object sender, RoutedEventArgs e)
        {
            //проверка на выбор
            if (ProductTypeBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип продукции!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MaterialTypeBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип материала!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //проверка пустых полей
            if (string.IsNullOrWhiteSpace(RequiredBox.Text) ||
                string.IsNullOrWhiteSpace(StockBox.Text) ||
                string.IsNullOrWhiteSpace(Param1Box.Text) ||
                string.IsNullOrWhiteSpace(Param2Box.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //проверка корректности
            if (!int.TryParse(RequiredBox.Text, out int required) || required < 0)
            {
                MessageBox.Show("Некорректное значение 'Требуемое количество'!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Некорректное значение 'Количество на складе'!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(Param1Box.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double p1) || p1 <= 0)
            {
                MessageBox.Show("Некорректное значение 'Параметр 1'!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(Param2Box.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double p2) || p2 <= 0)
            {
                MessageBox.Show("Некорректное значение 'Параметр 2'!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int productType = (int)ProductTypeBox.SelectedValue;
            int materialType = (int)MaterialTypeBox.SelectedValue;

            //выполнение расчета
            int result = CalculateMaterial.GetMaterialAmount(productType, materialType, required, stock, p1, p2);

            if (result == -1)
            {
                MessageBox.Show("Ошибка входных данных!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show($"Необходимое количество материала: {result}", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        //проверка для чисел с запятой
        private void OnlyDoubleInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;

            foreach (char c in e.Text)
            {
                //разрешаем только цифры и запятую
                if (!char.IsDigit(c) && c != ',')
                {
                    e.Handled = true;
                    return;
                }
            }

            //запрещаем 2 запятые
            if (e.Text == "," && tb.Text.Contains(","))
            {
                e.Handled = true;
                return;
            }

            //запрет запятой первым символом
            if (tb.Text.Length == 0 && e.Text == ",")
            {
                e.Handled = true;
                return;
            }
        }

        //проверка на ввод целых чисел
        private void OnlyIntInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }
        //кнопка назад
        private void button_Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}