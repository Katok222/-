using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoPartsPurchase
{
    internal static class Program
    {
        // Общий список закупленных запчастей
        public static List<string> partsList = new List<string>();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Инициализация конфигурации приложения
            ApplicationConfiguration.Initialize();

            // Запуск главной формы
            Application.Run(new Form1());
        }
    }
}
