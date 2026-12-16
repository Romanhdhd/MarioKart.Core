using System.Drawing;
using Shared;

namespace MarioKart.WinFormsApp;

/// <summary>Диалог ввода данных гонщика; возвращает DTO и не обращается к бизнес-логике.</summary>
public sealed class RacerEditForm : Form
{
    private readonly TextBox nameBox = new() { Location = new Point(110, 12), Width = 170 };
    private readonly TextBox kartBox = new() { Location = new Point(110, 47), Width = 170 };
    private readonly NumericUpDown speedBox = new() { Location = new Point(110, 82), Width = 170, Minimum = 1, Maximum = 200, Value = 50 };
    private readonly ComboBox weightBox = new() { Location = new Point(110, 117), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly int id;
    public RacerDto Result => new() { Id = id, Name = nameBox.Text.Trim(), Kart = kartBox.Text.Trim(), Speed = (int)speedBox.Value, WeightClass = weightBox.SelectedItem?.ToString() ?? "Medium" };
    public RacerEditForm(RacerDto? existing = null)
    {
        id = existing?.Id ?? 0; Text = existing == null ? "Добавить гонщика" : "Редактировать гонщика"; Size = new Size(330, 260); FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; MaximizeBox = false; MinimizeBox = false;
        nameBox.Text = existing?.Name ?? ""; kartBox.Text = existing?.Kart ?? ""; speedBox.Value = existing?.Speed ?? 50; weightBox.Items.AddRange(new object[] { "Light", "Medium", "Heavy" }); weightBox.SelectedItem = existing?.WeightClass ?? "Medium";
        Controls.AddRange(new Control[] { new Label { Text="Имя:", Location=new Point(15,15), AutoSize=true }, nameBox, new Label { Text="Карт:", Location=new Point(15,50), AutoSize=true }, kartBox, new Label { Text="Скорость:", Location=new Point(15,85), AutoSize=true }, speedBox, new Label { Text="Категория:", Location=new Point(15,120), AutoSize=true }, weightBox });
        var ok = new Button { Text="Сохранить", Location=new Point(40,165), Width=100 }; var cancel = new Button { Text="Отмена", Location=new Point(160,165), Width=100, DialogResult=DialogResult.Cancel };
        ok.Click += (_,_) => { if (string.IsNullOrWhiteSpace(nameBox.Text)) { MessageBox.Show("Введите имя гонщика!"); return; } DialogResult = DialogResult.OK; Close(); }; Controls.AddRange(new Control[] { ok, cancel }); AcceptButton = ok; CancelButton = cancel;
    }
}
