using System;

namespace WSUniversalLib
{
    /// <summary>
    /// Расчёт закупочного объёма с учётом коэффициента категории
    /// и страхового процента потерь поставщика.
    /// </summary>
    public class Calculation
    {
        /// <summary>
        /// Возвращает округлённый вверх закупочный объём.
        /// При некорректных входных данных возвращает -1.
        /// </summary>
        public int GetQuantityForOrder(
            int categoryId,
            int supplierId,
            int count,
            float price,
            float discount)
        {
            if (count <= 0 || price <= 0f ||
                float.IsNaN(price) || float.IsInfinity(price) ||
                float.IsNaN(discount) || float.IsInfinity(discount) ||
                discount < 0f || discount > 100f)
            {
                return -1;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15d;
                    break;
                case 2:
                    categoryCoefficient = 1.4d;
                    break;
                case 3:
                    categoryCoefficient = 2.05d;
                    break;
                default:
                    return -1;
            }

            double supplierLoss;
            switch (supplierId)
            {
                case 1:
                    supplierLoss = 0.003d;
                    break;
                case 2:
                    supplierLoss = 0.0012d;
                    break;
                default:
                    return -1;
            }

            double discountedPrice = (double)price * (1d - (double)discount / 100d);
            double requiredQuantity = count * discountedPrice * categoryCoefficient / (1d - supplierLoss);

            if (double.IsNaN(requiredQuantity) || double.IsInfinity(requiredQuantity) ||
                requiredQuantity < 0d || requiredQuantity > int.MaxValue)
            {
                return -1;
            }

            return (int)Math.Ceiling(requiredQuantity);
        }
    }
}
