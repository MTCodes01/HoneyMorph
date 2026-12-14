using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace HoneyMorphLauncher
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            string rootDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(
                Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar
            );

            string backendDir = Path.Combine(rootDir, "backend");
            string frontendDir = Path.Combine(rootDir, "frontend");
            string uvicornPath = Path.Combine(backendDir, ".venv", "Scripts", "uvicorn.exe");
            string frontendPkg = Path.Combine(frontendDir, "package.json");

            if (!File.Exists(uvicornPath))
            {
                MessageBox.Show(
                    "Backend virtual environment not found:\n" + uvicornPath,
                    "HoneyMorph Launcher",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (!File.Exists(frontendPkg))
            {
                MessageBox.Show(
                    "Frontend package.json not found:\n" + frontendPkg,
                    "HoneyMorph Launcher",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            StartTerminal(
                "HoneyMorph Backend",
                backendDir,
                ".venv\\Scripts\\uvicorn.exe app.main:app --reload"
            );

            StartTerminal(
                "HoneyMorph Frontend",
                frontendDir,
                "npm run dev"
            );
        }

        private static void StartTerminal(string title, string workingDir, string command)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = string.Format(
                    "/k title {0} && cd /d \"{1}\" && {2}",
                    title,
                    workingDir,
                    command
                ),
                WorkingDirectory = workingDir,
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }
    }
}
