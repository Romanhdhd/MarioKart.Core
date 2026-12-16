using System.Drawing;
using Shared;

namespace MarioKart.WinFormsApp;

/// <summary>Главное оконное представление: отображает гонщиков и отправляет действия пользователя презентеру.</summary>
public partial class Form1 : Form, IView
{
    private readonly ListBox listBoxRacers = new();
    public event Action? RacersRequested;
    public event Action<RacerDto>? AddRacerRequested;
    public event Action<RacerDto>? UpdateRacerRequested;
    public event Action<int>? DeleteRacerRequested;
    public event Action? FastestRacerRequested;
    public event Action? GroupByWeightRequested;

    /// <summary>Создаёт и настраивает главное окно.</summary>
    public Form1()
    {
        InitializeComponent();
        Text = "Mario Kart Manager"; Size = new Size(760, 470); StartPosition = FormStartPosition.CenterScreen;
        listBoxRacers.Location = new Point(15, 15); listBoxRacers.Size = new Size(520, 390);
        listBoxRacers.Font = new Font("Segoe UI", 10); Controls.Add(listBoxRacers);
        AddButton("Обновить", 555, 15, (_, _) => RacersRequested?.Invoke());
        AddButton("Добавить гонщика", 555, 60, AddClicked);
        AddButton("Редактировать", 555, 105, EditClicked);
        AddButton("Удалить", 555, 150, (_, _) => { if (Selected() is { } r) DeleteRacerRequested?.Invoke(r.Id); else ShowMessage("Выберите гонщика."); });
        AddButton("Самый быстрый", 555, 210, (_, _) => FastestRacerRequested?.Invoke());
        AddButton("Группировка по весу", 555, 255, (_, _) => GroupByWeightRequested?.Invoke());
        Load += (_, _) => RacersRequested?.Invoke();
    }

    private void AddButton(string text, int x, int y, EventHandler click)
    { var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(175, 35) }; button.Click += click; Controls.Add(button); }
    private RacerDto? Selected() => listBoxRacers.SelectedItem as RacerDto;

    private void AddClicked(object? sender, EventArgs e)
    { using var dialog = new RacerEditForm(); if (dialog.ShowDialog(this) == DialogResult.OK) AddRacerRequested?.Invoke(dialog.Result); }

    private void EditClicked(object? sender, EventArgs e)
    {
        var selected = Selected();
        if (selected == null) { ShowMessage("Выберите гонщика для редактирования."); return; }
        using var dialog = new RacerEditForm(selected);
        if (dialog.ShowDialog(this) == DialogResult.OK) UpdateRacerRequested?.Invoke(dialog.Result);
    }

    /// <summary>Отображает переданный список гонщиков.</summary>
    /// <param name="racers">Список DTO гонщиков.</param>
    public void ShowRacers(List<RacerDto> racers)
    { listBoxRacers.Items.Clear(); foreach (var racer in racers) listBoxRacers.Items.Add(racer); }

    /// <summary>Показывает информацию о самом быстром гонщике.</summary>
    /// <param name="racer">Самый быстрый гонщик или null, если список пуст.</param>
    public void ShowFastestRacer(RacerDto? racer)
    { ShowMessage(racer == null ? "Список пуст." : $"Самый быстрый гонщик: {racer.Name}\nСкорость: {racer.Speed}\nКарт: {racer.Kart}", "Лидер"); }

    /// <summary>Показывает гонщиков, сгруппированных по весовой категории.</summary>
    /// <param name="groups">Группы DTO по категориям веса.</param>
    public void ShowWeightGroups(Dictionary<string, List<RacerDto>> groups)
    {
        var lines = groups.Select(g => $"Категория [{g.Key}]:\n" + string.Join("\n", g.Value.Select(r => $" • {r.Name} (скорость: {r.Speed})")));
        ShowMessage(groups.Count == 0 ? "Список пуст." : string.Join("\n\n", lines), "Группировка по весу");
    }

    /// <summary>Отображает информационное сообщение.</summary>
    /// <param name="message">Текст сообщения.</param>
    /// <param name="title">Заголовок окна сообщения.</param>
    public void ShowMessage(string message, string title = "Информация")
    { MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information); }
}
