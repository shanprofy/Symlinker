namespace Symlinker
{
    using System.Diagnostics;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowseDestination_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.Description = "Select destination folder (where symlink will be created)";
            dlg.UseDescriptionForTitle = true;
            // Preselect current destination so it is shown in the folder picker
            var currentDest = txtDestination.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(currentDest))
            {
                dlg.SelectedPath = currentDest;
            }
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtDestination.Text = dlg.SelectedPath;
            }
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.Description = "Select source folder (the real folder to link to)";
            dlg.UseDescriptionForTitle = true;
            // Preselect current source so it is shown in the folder picker
            var currentSrc = txtSource.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(currentSrc))
            {
                dlg.SelectedPath = currentSrc;
            }
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtSource.Text = dlg.SelectedPath;
            }
        }

        private void btnCreateSymlink_Click(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            var dest = txtDestination.Text?.Trim();
            var src = txtSource.Text?.Trim();

            if (string.IsNullOrWhiteSpace(dest) || string.IsNullOrWhiteSpace(src))
            {
                lblStatus.Text = "Both source and destination must be provided.";
                return;
            }

            if (!Directory.Exists(dest))
            {
                lblStatus.Text = "Destination folder does not exist.";
                return;
            }

            if (!Directory.Exists(src))
            {
                lblStatus.Text = "Source folder does not exist.";
                return;
            }

            try
            {
                var folderName = Path.GetFileName(src.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                if (string.IsNullOrEmpty(folderName))
                {
                    lblStatus.Text = "Could not determine folder name from source path.";
                    return;
                }

                var fullDestLink = Path.Combine(dest, folderName);

                if (Directory.Exists(fullDestLink) || File.Exists(fullDestLink))
                {
                    lblStatus.Text = "A file or folder with the same name already exists at the destination. Will not overwrite.";
                    return;
                }

                // Build mklink command: mklink /D "dest" "source"
                var mklinkArgs = $"/c mklink /D \"{fullDestLink}\" \"{src}\"";

                var psi = new ProcessStartInfo("cmd.exe", mklinkArgs)
                {
                    UseShellExecute = true,
                    Verb = "runas",
                    CreateNoWindow = true,
                };

                var proc = Process.Start(psi);
                if (proc == null)
                {
                    lblStatus.Text = "Failed to start mklink process.";
                    return;
                }

                proc.WaitForExit();

                if (proc.ExitCode == 0)
                {
                    lblStatus.Text = $"Symbolic link created: {fullDestLink} -> {src}";
                }
                else
                {
                    lblStatus.Text = $"mklink failed with exit code {proc.ExitCode}. You may need to run as administrator.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}