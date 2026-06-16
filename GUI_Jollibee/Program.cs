using System;
using System.Data.SqlClient;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace GUI_Jollibee
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            while (true)
            {
                using (frmDangNhap frmDangNhap = new frmDangNhap())
                {
                    if (frmDangNhap.ShowDialog() != DialogResult.OK)
                        break;

                    using (frmMain main = new frmMain(frmDangNhap.NguoiDungDangNhap))
                    {
                        Application.Run(main);

                        if (!main.DangXuat)
                            break;
                    }
                }
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowUnhandledException(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            ShowUnhandledException(ex ?? new Exception("Ứng dụng gặp lỗi không xác định."));
        }

        private static void ShowUnhandledException(Exception ex)
        {
            string logPath = WriteErrorLog(ex);
            MessageBox.Show(
                BuildFriendlyMessage(ex, logPath),
                "Lỗi không mong muốn",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static string BuildFriendlyMessage(Exception ex, string logPath)
        {
            Exception root = GetRootException(ex);

            SqlException sql = root as SqlException;
            if (sql != null)
            {
                if (sql.Number == 547)
                    return "Dữ liệu không hợp lệ hoặc không đúng ràng buộc trong cơ sở dữ liệu.\n\n" +
                           "Vui lòng kiểm tra lại trạng thái, khóa ngoại hoặc các trường bắt buộc.\n\n" +
                           "Chi tiết đã được ghi tại:\n" + logPath;

                return "Không thể thao tác với cơ sở dữ liệu.\n\n" +
                       root.Message + "\n\n" +
                       "Chi tiết đã được ghi tại:\n" + logPath;
            }

            return "Ứng dụng gặp lỗi ngoài dự kiến.\n\n" +
                   root.Message + "\n\n" +
                   "Chi tiết đã được ghi tại:\n" + logPath;
        }

        private static Exception GetRootException(Exception ex)
        {
            if (ex == null)
                return new Exception("Lỗi không xác định.");

            while (ex.InnerException != null)
                ex = ex.InnerException;

            return ex;
        }

        private static string WriteErrorLog(Exception ex)
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, "error_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                File.WriteAllText(file, ex != null ? ex.ToString() : "Unknown error");
                return file;
            }
            catch
            {
                return "Không ghi được file log.";
            }
        }
    }
}
