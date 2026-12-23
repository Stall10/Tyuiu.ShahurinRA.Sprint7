namespace Tyuiu.ShahurinRA.Sprint7.Project.V2;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm_RA());
    }
}
