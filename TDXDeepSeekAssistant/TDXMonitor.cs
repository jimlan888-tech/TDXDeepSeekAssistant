
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace TDXDeepSeekAssistant
{
    public class TDXMonitor
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public static StockInfo GetCurrentStock()
        {
            var stockInfo = new StockInfo { IsValid = false };

            try
            {
                // 方法1：从前台窗口获取
                IntPtr hwnd = GetForegroundWindow();
                StringBuilder sb = new StringBuilder(256);
                GetWindowText(hwnd, sb, 256);
                string title = sb.ToString();

                if (title.Contains("通达信") || title.Contains("TDX"))
                {
                    stockInfo = ParseStockFromTitle(title);
                    if (stockInfo.IsValid)
                        return stockInfo;
                }

                // 方法2：搜索所有通达信窗口
                EnumWindows((hWnd, lParam) =>
                {
                    StringBuilder windowText = new StringBuilder(256);
                    GetWindowText(hWnd, windowText, 256);
                    string wTitle = windowText.ToString();

                    if (wTitle.Contains("通达信") || wTitle.Contains("TDX"))
                    {
                        var info = ParseStockFromTitle(wTitle);
                        if (info.IsValid)
                        {
                            stockInfo = info;
                            return false; // 停止枚举
                        }
                    }
                    return true; // 继续枚举
                }, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting stock info: {ex.Message}");
            }

            return stockInfo;
        }

        private static StockInfo ParseStockFromTitle(string title)
        {
            var stockInfo = new StockInfo { IsValid = false };

            try
            {
                // 模式1: 600000 浦发银行 - 通达信
                // 模式2: 000001 平安银行 [日线]
                // 模式3: SH600000 浦发银行

                // 尝试匹配6位股票代码
                var match = Regex.Match(title, @"(\d{6})\s*([^\s\-\[]+)");
                if (match.Success)
                {
                    stockInfo.Code = match.Groups[1].Value;
                    stockInfo.Name = match.Groups[2].Value.Trim();
                    stockInfo.IsValid = true;
                    return stockInfo;
                }

                // 尝试匹配带市场前缀的格式 (SH/SZ)
                match = Regex.Match(title, @"(SH|SZ|sh|sz)(\d{6})\s*([^\s\-\[]+)");
                if (match.Success)
                {
                    stockInfo.Code = match.Groups[2].Value;
                    stockInfo.Name = match.Groups[3].Value.Trim();
                    stockInfo.IsValid = true;
                    return stockInfo;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing stock info: {ex.Message}");
            }

            return stockInfo;
        }

        public static string GetStockMarket(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 6)
                return "";

            // 上海: 600xxx, 601xxx, 603xxx, 688xxx
            if (code.StartsWith("60") || code.StartsWith("688"))
                return "SH";

            // 深圳: 000xxx, 001xxx, 002xxx, 003xxx, 300xxx
            if (code.StartsWith("00") || code.StartsWith("30"))
                return "SZ";

            return "";
        }
    }
}