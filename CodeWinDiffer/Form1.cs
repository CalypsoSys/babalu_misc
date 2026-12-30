using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CodeWinDiffer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            _diffTxt.ReadOnly = true;
            _diffTxt.PlaceholderText = "Click Diff to select a comparison tool";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            using var picker = new OpenFileDialog
            {
                Title = "Choose a trusted text comparison program",
                Filter = "Programs (*.exe)|*.exe",
                FileName = _diffTxt.Text
            };
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            _diffTxt.Text = picker.FileName;
            _diffBtn.Enabled = false;
            DirectoryInfo folder = null;
            try
            {
                folder = Directory.CreateTempSubdirectory("CodeWinDiffer-");
                var start = new ProcessStartInfo(picker.FileName) { UseShellExecute = false };
                foreach (var (name, source) in new[] { ("left.txt", _code1Txt.Text), ("right.txt", _code2Txt.Text) })
                {
                    string path = Path.Combine(folder.FullName, name);
                    File.WriteAllText(path, _sortChk.Checked ? SortTextLines(source) : source);
                    start.ArgumentList.Add(path);
                }

                using var tool = Process.Start(start);
                if (tool != null) await tool.WaitForExitAsync();
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Comparison failed");
            }
            finally
            {
                _diffBtn.Enabled = true;
                if (folder != null)
                {
                    try
                    {
                        File.Delete(Path.Combine(folder.FullName, "left.txt"));
                        File.Delete(Path.Combine(folder.FullName, "right.txt"));
                        folder.Delete();
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show(this, error.Message, "Check temporary files in " + folder.FullName);
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!_diffBtn.Enabled && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Close the comparison program first.");
            }
        }

        private static string SortTextLines(string input)
        {
            var lines = input.ReplaceLineEndings("\n").Split('\n');
            return string.Join(Environment.NewLine, lines.OrderBy(line => line, StringComparer.Ordinal));
        }
    }
}
