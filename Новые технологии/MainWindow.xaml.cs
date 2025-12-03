using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Новые_технологии
{
    public partial class MainWindow : Window
    {
        NewTechnologyEntities db = new NewTechnologyEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadDeliveries();
        }

        //модель для отображения данных
        public class DeliveryView
        {
            public int Id { get; set; } 
            public string PartnerInfo { get; set; }
            public string Address { get; set; }
            public string Phone { get; set; }
            public int Rating { get; set; }
            public string DeliveryCost { get; set; }
        }

        //расчет стоимости заявки
        private double CalculateDeliveryCost(int deliveryId)
        {
            var items = db.Sostav_deliveries
                          .Where(s => s.Delivery == deliveryId)
                          .ToList();

            double cost = 0;

            foreach (var item in items)
            {
                var product = db.Products.FirstOrDefault(p => p.Id == item.Product);
                if (product != null)
                {
                    double quantity = item.Quantity ?? 0;
                    double minCost = product.Minimum_cost ?? 0.0;
                    cost += quantity * minCost;
                }
            }

            return cost;
        }

        //загрузка заявок
        private void LoadDeliveries()
        {
            var deliveries = db.Deliveries.ToList();

            var list = deliveries.Select(d => new DeliveryView
            {
                Id = d.Id,
                PartnerInfo = $"{d.Partner1.Partner_type1.Name} | {d.Partner1.Name}",
                Address = d.Partner1.Address,
                Phone = d.Partner1.Phone,
                Rating = d.Partner1.Rating ?? 0,
                DeliveryCost = CalculateDeliveryCost(d.Id).ToString("0.00") + " ₽"
            }).ToList();

            DeliveryList.ItemsSource = list; //вывод заявок в элемент формы
        }

        //событие для редактирования
        private void DeliveryItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is DeliveryView delivery)
            {
                AddEditDeliveryWindow editWindow = new AddEditDeliveryWindow(delivery.Id);
                editWindow.ShowDialog();
                LoadDeliveries();  //обновление списка после редактирования
            }
        }

        //кнопка добавить
        private void button_AddDelivery_Click(object sender, RoutedEventArgs e)
        {
            AddEditDeliveryWindow addWindow = new AddEditDeliveryWindow(); 
            addWindow.ShowDialog();
            LoadDeliveries();  //обновление списка после добавления
        }

        //кнопка расчет материала
        private void button_CalcMaterial_Click(object sender, RoutedEventArgs e)
        {
            CalculateMaterialWindow calcWindow = new CalculateMaterialWindow();
            calcWindow.Show();
            this.Close();
        }
    }
}