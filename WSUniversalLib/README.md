# WSUniversalLib

Библиотека классов для расчёта закупочного объёма товаров по заданию учебной практики. Проект собирается в `WSUniversalLib.dll` и предназначен для подключения к другим .NET-приложениям.

## Состав

- Пространство имён: `WSUniversalLib`.
- Публичный класс: `Calculation`.
- Публичный метод экземпляра: `GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)`.
- Возвращаемый тип: `int`.
- Целевая платформа: .NET Framework 4.8.

## Правила расчёта

Коэффициент категории: 1 -> 1.15; 2 -> 1.4; 3 -> 2.05.

Потери поставщика: 1 -> 0.3% (0.003); 2 -> 0.12% (0.0012).

Формула:

`ceil(count * price * (1 - discount / 100) * categoryCoefficient / (1 - supplierLoss))`

При неизвестных идентификаторах, нулевом/отрицательном количестве или цене, скидке за пределами 0..100%, NaN/Infinity и переполнении возвращается `-1`. Скидка 100% допустима и даёт результат 0.

## Пример из задания

`GetQuantityForOrder(3, 1, 15, 200f, 10f)` -> `5552`.

## Сборка

Откройте `ShoeStore.sln` в Visual Studio 2019/2022, выберите конфигурацию Debug или Release и выполните Build Solution. DLL создаётся в `WSUniversalLib/bin/Debug/WSUniversalLib.dll` либо `WSUniversalLib/bin/Release/WSUniversalLib.dll`.

## Проверка

В проект `WSUniversalLib.Tests` включён консольный набор проверок. Запустите этот проект как стартовый, чтобы проверить пример из задания, все коэффициенты, граничное значение скидки и ошибки входных данных.
