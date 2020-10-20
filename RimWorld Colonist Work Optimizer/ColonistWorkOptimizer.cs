using System;
using System.Threading;
using System.Windows.Forms;

namespace RimWorld_Colonist_Work_Optimizer {
    /// <summary>
    ///     Computes and displays information about a RimWorld colony and its colonists to aid in selecting appropriate work
    ///     priorities.
    /// </summary>
    internal static class ColonistWorkOptimizer {
        /// <summary>
        ///     The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main() {
            Application.ThreadException += ThreadException;
            AppDomain.CurrentDomain.UnhandledException += UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMain());
        }

        /// <summary>
        ///     Displays a <see cref="MessageBox" /> with exception info for <see cref="ThreadException" />s.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender.
        /// </param>
        /// <param name="e">
        ///     The <see cref="ThreadExceptionEventArgs" /> containing exception information.
        /// </param>
        private static void ThreadException(object sender, ThreadExceptionEventArgs e) {
            MessageBox.Show(e.Exception.ToString());
        }

        /// <summary>
        ///     Displays a <see cref="MessageBox" /> with exception information for <see cref="UnhandledException" />s.
        /// </summary>
        /// <param name="sender">
        ///     Generic object sender.
        /// </param>
        /// <param name="e">
        ///     The <see cref="UnhandledExceptionEventArgs" /> containing exception information.
        /// </param>
        private static void UnhandledException(object sender, UnhandledExceptionEventArgs e) {
            MessageBox.Show(e.ExceptionObject.ToString());
        }
    }
}