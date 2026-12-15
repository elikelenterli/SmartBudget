using System.Runtime.InteropServices;

namespace SmartBudget.UI;

public static class WindowHelper
{
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    // Göstərilən elementlərdən tutub pəncərəni sürükləmək olsun
    public static void MakeDraggable(Form form, params Control[] handles)
    {
        foreach (var c in handles.Append(form))
        {
            c.MouseDown += (_, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                ReleaseCapture();
                SendMessage(form.Handle, 0xA1, 0x2, 0);
            };
        }
    }

    // Windows 11-də yuvarlaq pəncərə küncləri
    public static void RoundCorners(Form form)
    {
        form.HandleCreated += (_, _) =>
        {
            int preference = 2;
            DwmSetWindowAttribute(form.Handle, 33, ref preference, sizeof(int));
        };
    }
}