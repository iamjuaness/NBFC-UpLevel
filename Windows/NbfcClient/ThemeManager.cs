using Microsoft.Win32;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace NbfcClient
{
    public static class ThemeManager
    {
        public const string Auto = "System";
        public const string Light = "Light";
        public const string Dark = "Dark";

        private const int DwmUseImmersiveDarkMode = 20;
        private static ResourceDictionary current;
        private static bool isDark;

        public static string[] AvailableThemes { get; } = { Auto, Light, Dark };

        // The theme dictionaries only hold colors. Control styles use them with DynamicResource.
        public static void Apply(string theme)
        {
            isDark = theme == Dark || (theme != Light && SystemUsesDarkTheme());

            var dictionary = new ResourceDictionary
            {
                Source = new Uri(
                    "/NoteBookFanControl;component/Themes/" + (isDark ? "Dark" : "Light") + ".xaml",
                    UriKind.Relative)
            };

            var merged = Application.Current.Resources.MergedDictionaries;

            if (current != null)
            {
                merged.Remove(current);
            }

            merged.Add(dictionary);
            current = dictionary;

            foreach (Window window in Application.Current.Windows)
            {
                ApplyTitleBar(window);
            }
        }

        // Makes the Windows title bar follow the theme. Older Windows versions ignore this call.
        public static void ApplyTitleBar(Window window)
        {
            IntPtr handle = new WindowInteropHelper(window).Handle;

            if (handle != IntPtr.Zero)
            {
                int value = isDark ? 1 : 0;
                DwmSetWindowAttribute(handle, DwmUseImmersiveDarkMode, ref value, sizeof(int));
            }
        }

        private static bool SystemUsesDarkTheme()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    // 0 means the apps use the dark theme. The value is missing on old Windows versions.
                    return key?.GetValue("AppsUseLightTheme") is int light && light == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
    }
}
