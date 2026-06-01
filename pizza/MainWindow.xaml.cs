using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pizza
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int priceMargarita = 450;
        private int pricePepperoni = 550;
        private int priceHawaii = 500;
        private int priceCola = 100;
        private int priceJuice = 80;
        private int priceWater = 50;
        private int priceCheese = 60;
        private int priceBecon = 90;
        private int priceOlive = 110;
        private int priceMushrum = 75;
        private int deliveryPrice = 250;
        private bool promoActive = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        //получаем цену выбраной пиццы
        private int GetPizzaPrice()
        {
            if (MargaritaRbtn.IsChecked == true)
                return priceMargarita;
            if (PepperoniRbtn.IsChecked == true)
                return pricePepperoni;
            else
                return priceHawaii;
        }
        //получаем название пиццы
        private string GetPizzaName()
        {
            if (MargaritaRbtn.IsChecked == true)
                return "Маргарита";
            if (PepperoniRbtn.IsChecked == true)
                return "Пепперони";
            else
                return "Гавайская";
        }
        //получаем количество
        private int GetQuantity()
        {
            if (int.TryParse(QuantityTb.Text, out int quantity))
                return quantity;
            return 1;
        }
        //Получаем цену напитков
        private int GetDrinkPrice()
        {
            if (DrinkChbx.IsChecked != true)
                return 0;

            if (ColaRbtn.IsChecked == true)
                return priceCola;
            if (JuiceRbtn.IsChecked == true)
                return priceJuice;
            else
                return priceWater;
        }
        //получаем название напитков
        private string GetDrinkName()
        {
            if (DrinkChbx.IsChecked != true)
                return "не выбран";

            if (ColaRbtn.IsChecked == true)
                return "Кола";
            if (JuiceRbtn.IsChecked == true)
                return "Сок";
            else
                return "Вода";
        }

        private int GetDopIngredionPrice()
        {
            int price = 0;
            if (CheeseChbx.IsChecked == true)
                price += priceCheese;
            if (BaconChbx.IsChecked == true)
                price += priceBecon;
            if (OliveChbx.IsChecked == true)
                price += priceOlive;
            if (MushroomsChbx.IsChecked == true)
                price += priceMushrum;

            return price;
        }
        private string GetDopIngredionName()
        {
            string cheese = null;
            string becon = null;
            string olive = null;
            string mushrum = null;
            string ingredName;

            if (CheeseChbx.IsChecked == true)
                cheese = " сыр ";
            if (BaconChbx.IsChecked == true)
                becon = " бекон ";
            if (OliveChbx.IsChecked == true)
                olive = " оливки ";
            if (MushroomsChbx.IsChecked == true)
                mushrum = " грибы ";

            if (CheeseChbx.IsChecked == false && BaconChbx.IsChecked == false && OliveChbx.IsChecked == false && MushroomsChbx.IsChecked == false)
            {
                ingredName = "Не выбраны";
            }
            else
                ingredName = cheese + becon + olive + mushrum;
            return ingredName.Trim();
        }

        private int GetDeliveryPrice()
        {
            if (PickupRbt.IsChecked == true)
                return 0;
            else
                return deliveryPrice;
        }

        private string GetDeliveryName()
        {
            if (PickupRbt.IsChecked == true)
                return "Самовывоз";
            else
                return "Доставка - 250 руб.";
        }
        private int CalculateTotal()
        {
            int pizzaPrice = GetPizzaPrice();
            int kol = GetQuantity();
            int drinkPrice = GetDrinkPrice();
            int dopPrice = GetDopIngredionPrice();
            int delivery = GetDeliveryPrice();
            int total = (pizzaPrice * kol) + drinkPrice + dopPrice + delivery;
            if (promoActive == true)
            {
                total = total - (total * 20 / 100);
            }

            return total;
        }

        private void UpdateTotal()
        {
            int total = CalculateTotal();
            TotalTl.Text = $"Итого: {total} руб.";
            if (total > 1000)
            {
                TotalTl.Foreground = Brushes.Green;
            }
            else
            {
                TotalTl.Foreground = Brushes.Black;
            }
        }
        private void AnyParameter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateTotal();
        }
        private void MinusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity > 1)
            {
                QuantityTb.Text = (quantity - 1).ToString();
                UpdateTotal();
            }
        }

        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity < 10)
            {
                QuantityTb.Text = (quantity + 1).ToString();
                UpdateTotal();
            }
        }

        private void DrinkChbx_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DrinkChbx.IsChecked == true;
            DrinkPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            string pizzaName = GetPizzaName();
            int quant = GetQuantity();
            string drinkName = GetDrinkName();
            int total = (GetPizzaPrice() * quant) + GetDrinkPrice();

            string message = "ВАШ ЗАКАЗ\n" +
                            $"Пицца: {pizzaName}, {quant} шт.\n" +
                            $"Напиток: {drinkName}\n" +
                            $"Сумма: {total} руб.\n" +
                            "Спасибо за заказ";
            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
            ResetAll();
        }

        private void ReserBtn_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
        }
        private void ResetAll()
        {
            MargaritaRbtn.IsChecked = true;
            QuantityTb.Text = "1";
            DrinkChbx.IsChecked = false;
            WaterRbtn.IsChecked = true;
            DrinkPanel.IsEnabled = false;
            PickupRbt.IsChecked = true;
            CheeseChbx.IsChecked = false;
            BaconChbx.IsChecked = false;
            OliveChbx.IsChecked = false;
            MushroomsChbx.IsChecked = false;
            promoActive = false;
            PromoCod.Text = "Введите промокод";
            UpdateTotal();
        }
        private void CheckPromoBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PromoCod.Text == "123Пиццерия")
            {
                if (promoActive == false)
                {
                    promoActive = true;
                    MessageBox.Show("Промокод активирован! Скидка 10%", "Успех",  MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateTotal();
                }
                else
                {
                    MessageBox.Show("Промокод уже активирован!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Неверный промокод! Попробуйте еще раз", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
