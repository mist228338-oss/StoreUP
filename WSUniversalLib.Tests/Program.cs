using System;
using WSUniversalLib;

namespace WSUniversalLib.Tests
{
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static void Main()
        {
            Calculation calculation = new Calculation();

            Check("Пример из задания", 5552,
                calculation.GetQuantityForOrder(3, 1, 15, 200f, 10f));
            Check("Категория 1, поставщик 1", 1154,
                calculation.GetQuantityForOrder(1, 1, 10, 100f, 0f));
            Check("Категория 2, поставщик 2", 127,
                calculation.GetQuantityForOrder(2, 2, 1, 100f, 10f));
            Check("Скидка 100 процентов", 0,
                calculation.GetQuantityForOrder(1, 2, 1, 100f, 100f));

            Check("Неизвестная категория", -1,
                calculation.GetQuantityForOrder(4, 1, 1, 100f, 0f));
            Check("Неизвестный поставщик", -1,
                calculation.GetQuantityForOrder(1, 3, 1, 100f, 0f));
            Check("Нулевое количество", -1,
                calculation.GetQuantityForOrder(1, 1, 0, 100f, 0f));
            Check("Нулевая цена", -1,
                calculation.GetQuantityForOrder(1, 1, 1, 0f, 0f));
            Check("Отрицательная цена", -1,
                calculation.GetQuantityForOrder(1, 1, 1, -1f, 0f));
            Check("Отрицательная скидка", -1,
                calculation.GetQuantityForOrder(1, 1, 1, 100f, -1f));
            Check("Скидка больше 100 процентов", -1,
                calculation.GetQuantityForOrder(1, 1, 1, 100f, 101f));
            Check("NaN в цене", -1,
                calculation.GetQuantityForOrder(1, 1, 1, float.NaN, 0f));
            Check("Переполнение результата", -1,
                calculation.GetQuantityForOrder(3, 1, int.MaxValue, float.MaxValue, 0f));

            Console.WriteLine();
            Console.WriteLine("Проверено: {0}; успешно: {1}; ошибок: {2}",
                _passed + _failed, _passed, _failed);
            Environment.ExitCode = _failed == 0 ? 0 : 1;
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }

        private static void Check(string name, int expected, int actual)
        {
            if (expected == actual)
            {
                _passed++;
                Console.WriteLine("[OK]   {0}: {1}", name, actual);
            }
            else
            {
                _failed++;
                Console.WriteLine("[FAIL] {0}: ожидалось {1}, получено {2}", name, expected, actual);
            }
        }
    }
}
