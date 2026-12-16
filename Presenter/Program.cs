using MarioKart.ConsoleApp;
using MarioKart.WinFormsApp;
using System.Text;
using System.Windows.Forms;

namespace Presenter;

/// <summary>Единая точка входа приложения, выбирающая консольное или оконное представление.</summary>
internal static class Program
{
    /// <summary>Запускает выбранный пользовательский интерфейс.</summary>
    [STAThread]
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\n=== MARIO KART ===");
            Console.WriteLine("1 - Консоль");
            Console.WriteLine("2 - Windows Forms");
            Console.WriteLine("0 - Выход");
            Console.Write("Выбор: ");
            switch (Console.ReadLine())
            {
                case "1":
                    var console = new ConsoleView();
                    using (CompositionRoot.Connect(console)) console.Run();
                    return;
                case "2":
                    ApplicationConfiguration.Initialize();
                    using (var form = new Form1())
                    using (CompositionRoot.Connect(form)) Application.Run(form);
                    return;
                case "0":
                case null: return;
                default: Console.WriteLine("Нет такого пункта."); break;
            }
        }
    }
}
