using System;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace WpfComClient64
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnTest_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();

            try
            {
                string clsidStr = "480B42D8-3934-47FF-B20D-5FC280FEC649";
                Guid clsid = new Guid(clsidStr);

                sb.AppendLine($"CLSID: {{{clsidStr}}}");
                sb.AppendLine($"呼び出し元: {(Environment.Is64BitProcess ? "64bit" : "32bit")} プロセス");
                sb.AppendLine();

                // レジストリからDLLパスを取得
                string? dllPath = GetInprocServer32Path(clsidStr);
                if (dllPath != null)
                {
                    sb.AppendLine($"InprocServer32: {Path.GetFileName(dllPath)}");
                }

                // AppID / DllSurrogate の確認
                string? surrogate = GetDllSurrogate(clsidStr);
                if (surrogate != null)
                {
                    sb.AppendLine($"DllSurrogate: {(surrogate == "" ? "(空文字 = dllhost.exe)" : surrogate)}");
                }
                else
                {
                    sb.AppendLine("DllSurrogate: 未設定");
                }

                sb.AppendLine();

                Type? t = Type.GetTypeFromCLSID(clsid);
                if (t == null)
                {
                    sb.AppendLine("Type取得失敗");
                    TxtResult.Text = sb.ToString();
                    return;
                }

                dynamic obj = Activator.CreateInstance(t)!;
                int result = obj.Add(2, 3);

                sb.AppendLine($"Add(2, 3) = {result}");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"エラー: {ex.Message}");
            }

            TxtResult.Text = sb.ToString();
        }

        private static string? GetInprocServer32Path(string clsid)
        {
            // 32bit DLL は WOW6432Node 側にある
            string[] keys =
            [
                $@"CLSID\{{{clsid}}}\InprocServer32",
                $@"WOW6432Node\CLSID\{{{clsid}}}\InprocServer32",
            ];

            foreach (var key in keys)
            {
                using var reg = Registry.ClassesRoot.OpenSubKey(key);
                if (reg?.GetValue(null) is string path)
                    return path;
            }
            return null;
        }

        private static string? GetDllSurrogate(string clsid)
        {
            // AppID を CLSID から取得
            string[] clsidKeys =
            [
                $@"CLSID\{{{clsid}}}",
                $@"WOW6432Node\CLSID\{{{clsid}}}",
            ];

            foreach (var clsidKey in clsidKeys)
            {
                using var reg = Registry.ClassesRoot.OpenSubKey(clsidKey);
                if (reg?.GetValue("AppID") is string appId)
                {
                    using var appIdReg = Registry.ClassesRoot.OpenSubKey($@"AppID\{appId}");
                    if (appIdReg != null)
                    {
                        object? val = appIdReg.GetValue("DllSurrogate");
                        if (val is string s)
                            return s;
                    }
                }
            }
            return null;
        }
    }
}
