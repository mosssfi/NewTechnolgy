using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Новые_технологии
{
    public partial class AddEditDeliveryWindow : Window
    {
        private NewTechnologyEntities db = new NewTechnologyEntities();
        private Delivery _delivery;
        private Partner _partner;

        public AddEditDeliveryWindow(int? deliveryId = null)
        {
            InitializeComponent();

            //загрузка типов партнера
            PartnerTypeBox.ItemsSource = db.Partner_types.ToList();
            PartnerTypeBox.DisplayMemberPath = "Name";
            PartnerTypeBox.SelectedValuePath = "Id";

            //загрузка списка партнеров
            PartnerSelectBox.ItemsSource = db.Partners.ToList();
            PartnerSelectBox.DisplayMemberPath = "Name";
            PartnerSelectBox.SelectedValuePath = "Id";

            LoadProducts();

            //изменение заголовка в зависимости от функции окна
            if (deliveryId == null)
            {
                HeaderText.Text = "Добавление заявки";
                this.Title = "Добавление заявки";
            }
            else
            {
                HeaderText.Text = "Редактирование заявки";
                this.Title = "Редактирование заявки";

                //загрузка данных выбранной заявки
                _delivery = db.Deliveries.FirstOrDefault(d => d.Id == deliveryId);

                if (_delivery != null)
                {
                    _partner = _delivery.Partner1;

                    PartnerSelectBox.SelectedItem = _partner;
                    PartnerSelectBox.IsEnabled = false;

                    PartnerTypeBox.SelectedValue = _partner.Partner_type;
                    PartnerTypeBox.IsEnabled = false;

                    LoadPartnerData(_partner);
                    LoadDeliveryProducts();
                }
            }
        }

        //загрузка товаров
        private void LoadProducts()
        {
            ProductsGrid.ItemsSource = db.Products
                .Select(p => new ProductView
                {
                    Id = p.Id,
                    Name = p.Name,
                    Quantity = 0,
                    IsSelected = false
                })
                .ToList();
        }

        //загрузка данных партнера после выбора
        private void PartnerSelectBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PartnerSelectBox.SelectedItem is Partner p)
            {
                _partner = p;

                PartnerTypeBox.SelectedValue = p.Partner_type;
                PartnerTypeBox.IsEnabled = false;

                LoadPartnerData(p);
            }
        }

        //отображение данных партнера
        private void LoadPartnerData(Partner p)
        {
            DirectorBox.Text = p.Director;
            AddressBox.Text = p.Address;
            PhoneBox.Text = p.Phone;
            EmailBox.Text = p.Email;
            RatingBox.Text = p.Rating?.ToString();
        }

        //загрузка товаров в заявке
        private void LoadDeliveryProducts()
        {
            var items = db.Sostav_deliveries.Where(s => s.Delivery == _delivery.Id).ToList();

            foreach (var s in items)
            {
                var row = ProductsGrid.Items.Cast<ProductView>().FirstOrDefault(p => p.Id == s.Product);
                if (row != null)
                {
                    row.IsSelected = true;
                    row.Quantity = s.Quantity ?? 0;
                }
            }
            ProductsGrid.Items.Refresh();
        }

        //кнопка сохранить
        private void button_Save_Click(object sender, RoutedEventArgs e)
        {
            //проверка на пустоту полей
            if (_partner == null)
            {
                MessageBox.Show("Выберите партнёра!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selected = ProductsGrid.Items.Cast<ProductView>()
                .Where(p => p.IsSelected)
                .ToList();

            if (!selected.Any())
            {
                MessageBox.Show("Нельзя сохранить заявку без товаров!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (var p in selected)
            {
                if (p.Quantity <= 0)
                {
                    MessageBox.Show($"У товара «{p.Name}» указано некорректное количество!",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            //создание заявки
            if (_delivery == null)
            {
                _delivery = new Delivery
                {
                    Partner = _partner.Id
                };

                db.Deliveries.Add(_delivery);
                db.SaveChanges();
            }
            else
            {
                if (!selected.Any())
                {
                    MessageBox.Show("Нельзя сохранить заявку без товаров!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            var old = db.Sostav_deliveries.Where(s => s.Delivery == _delivery.Id).ToList();
            db.Sostav_deliveries.RemoveRange(old);

            //создание состава заявки
            foreach (var item in selected)
            {
                db.Sostav_deliveries.Add(new Sostav_delivery
                {
                    Delivery = _delivery.Id,
                    Product = item.Id,
                    Quantity = item.Quantity
                });
            }

            db.SaveChanges();

            MessageBox.Show("Заявка успешно сохранена!", "Готово",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        //кнопка назад
        private void button_Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        //модель для отображения данных
        public class ProductView
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public bool IsSelected { get; set; }
            public int Quantity { get; set; }
        }
    }
}