# Mario Kart Manager — лабораторная №3

Открыть `MarioKart.Core.slnx` в Visual Studio с поддержкой .NET 10 и WinForms.

- `MarioKart.Core` — модель (Racer и IDomainObject).
- `DataAccessLayer` — репозитории EF Core и Dapper, Unit of Work.
- `BusinessLogic` — RacerService (CRUD), RacerStatistics (две бизнес-функции), Logic и DI-контейнер.
- `MarioKart.ConsoleApp` и `MarioKart.WinFormsAp` — два представления, работающие через ILogic.

По умолчанию используется EF Core. Для Dapper можно передать аргумент `--dapper` в параметры запуска (или временно передать `true` в CreateContainer в Program.cs).
База MarioKart.db создаётся автоматически рядом с решением при первом запуске. Оба приложения используют одну базу. Начальные гонщики: Mario, Bowser, Toad.

Пакеты NuGet из примера Genshin находятся в папке NuGetPackages. Для восстановления пакетов используется локальный источник.

Проверка: добавить гонщика в консоли, открыть WinForms и убедиться, что он появился. Изменить скорость, проверить самого быстрого и группировку по весу, удалить гонщика. Повторить с Dapper. Сборка и запуск требуют установленного .NET 10 SDK и Windows для WinForms.
