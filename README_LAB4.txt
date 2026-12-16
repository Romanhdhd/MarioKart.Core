MarioKart — Лабораторная работа №4 (MVP), структура по образцу GenshinImpact4

Запуск: откройте MarioKart.Core.slnx и назначьте проект Presenter запускаемым.
При старте Presenter предлагает выбрать консольное или Windows Forms представление.
CompositionRoot создаёт контейнер зависимостей, получает ILogic и подключает RacerPresenter к выбранному IView.
WinForms и ConsoleApp являются библиотеками представлений и не содержат собственных точек входа.
Model содержит доменную сущность Racer; BusinessLogic содержит бизнес-операции; Shared содержит DTO и контракт IView.

Для запуска требуется Windows и .NET 10 SDK.
