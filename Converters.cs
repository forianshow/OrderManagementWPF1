using OrderManagementWPF.Models;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace OrderManagementWPF
{
    // Конвертер для проверки, является ли торговая точка универмагом или магазином
    public class IsDepartmentStoreOrShopConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int tradingPointId)
            {
                // В реальной системе здесь был бы запрос к базе данных
                return tradingPointId == 1 || tradingPointId == 2; // Пример
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для видимости кнопок управления заказами
    public class OrderStatusToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is OrderStatus status && parameter is OrderStatus requiredStatus)
            {
                // Определяем, можно ли выполнить действие для текущего статуса
                switch (requiredStatus)
                {
                    case OrderStatus.Completed:
                        return status == OrderStatus.Delivered ? Visibility.Visible : Visibility.Collapsed;
                    case OrderStatus.Delivered:
                        return status == OrderStatus.Shipped ? Visibility.Visible : Visibility.Collapsed;
                    case OrderStatus.Cancelled:
                        return status == OrderStatus.Draft ||
                               status == OrderStatus.Confirmed ||
                               status == OrderStatus.InProgress ?
                               Visibility.Visible : Visibility.Collapsed;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для отображения описаний перечислений
    public class EnumDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Enum enumValue)
            {
                return GetEnumDescription(enumValue);
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false)
                .FirstOrDefault() as System.ComponentModel.DescriptionAttribute;

            return attribute?.Description ?? value.ToString();
        }
    }
}