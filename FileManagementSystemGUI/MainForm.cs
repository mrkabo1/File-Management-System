using System.Diagnostics;

namespace FileManagementSystemGUI
{
    public partial class MainForm : Form
    {
        private TextBox txtPath;
        private Button btnGo, btnUp, btnRefresh;
        private DataGridView gridFiles;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        private string currentPath = "";

        public MainForm()
        {
            InitializeComponent();
            BuildCustomUI();
            LoadDirectory(Directory.GetCurrentDirectory());
        }

        // =========================================================
        // 1. USER INTERFACE
        // =========================================================
        private void BuildCustomUI()
        {
            this.Text = "File Management System - Debuggers Team";
            this.Size = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };

            btnUp = new Button { Text = "⬆ Up", Width = 70, Height = 30, Location = new Point(10, 10), BackColor = Color.FromArgb(50, 50, 50), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnUp.Click += (s, e) => GoUp();

            txtPath = new TextBox { Location = new Point(90, 12), Width = 600, Height = 25, BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtPath.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadDirectory(txtPath.Text); };

            btnGo = new Button { Text = "Go", Width = 60, Height = 30, Location = new Point(700, 10), BackColor = Color.FromArgb(50, 50, 50), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnGo.Click += (s, e) => LoadDirectory(txtPath.Text);

            btnRefresh = new Button { Text = "🔄", Width = 40, Height = 30, Location = new Point(765, 10), BackColor = Color.FromArgb(50, 50, 50), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnRefresh.Click += (s, e) => LoadDirectory(currentPath);

            topPanel.Controls.AddRange(new Control[] { btnUp, txtPath, btnGo, btnRefresh });

            // --- DATA GRID ---
            gridFiles = new DataGridView();
            gridFiles.Dock = DockStyle.Fill;
            gridFiles.BackgroundColor = Color.FromArgb(30, 30, 30);
            gridFiles.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
            gridFiles.DefaultCellStyle.ForeColor = Color.White;
            gridFiles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            gridFiles.DefaultCellStyle.SelectionForeColor = Color.White;
            gridFiles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            gridFiles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridFiles.EnableHeadersVisualStyles = false;
            gridFiles.RowHeadersVisible = false;
            gridFiles.AllowUserToAddRows = false;
            gridFiles.AllowUserToDeleteRows = false;
            gridFiles.ReadOnly = true;
            gridFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFiles.MultiSelect = false;
            gridFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridFiles.Columns.Add("Name", "Name");
            gridFiles.Columns.Add("Type", "Type");
            gridFiles.Columns.Add("Size", "Size");
            gridFiles.Columns.Add("Modified", "Date Modified");

            gridFiles.Columns["Name"].FillWeight = 40;
            gridFiles.Columns["Type"].FillWeight = 15;
            gridFiles.Columns["Size"].FillWeight = 15;
            gridFiles.Columns["Modified"].FillWeight = 20;

            gridFiles.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedItem(); };

            // --- BOTTOM PANEL ---
            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(10) };

            Button btnOpen = CreateActionButton("📂 Open", 10, 10);
            Button btnNewFile = CreateActionButton("📄 New File", 100, 10);
            Button btnNewFolder = CreateActionButton("📁 New Folder", 190, 10);
            Button btnDelete = CreateActionButton("❌ Delete", 280, 10);

            Button btnCopy = CreateActionButton("📋 Copy", 10, 50);
            Button btnMove = CreateActionButton("✂ Move", 100, 50);
            Button btnRename = CreateActionButton("✏ Rename", 190, 50);
            Button btnInfo = CreateActionButton("ℹ Info", 280, 50);

            btnOpen.Click += (s, e) => OpenSelectedItem();
            btnNewFile.Click += (s, e) => CreateNewFile();
            btnNewFolder.Click += (s, e) => CreateNewFolder();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnCopy.Click += (s, e) => CopySelected();
            btnMove.Click += (s, e) => MoveSelected();
            btnRename.Click += (s, e) => RenameSelected();
            btnInfo.Click += (s, e) => ShowFileInfo();

            bottomPanel.Controls.AddRange(new Control[] { btnOpen, btnNewFile, btnNewFolder, btnDelete, btnCopy, btnMove, btnRename, btnInfo });

            // --- STATUS BAR ---
            statusStrip = new StatusStrip { BackColor = Color.FromArgb(20, 20, 20), ForeColor = Color.Gray };
            lblStatus = new ToolStripStatusLabel { Text = "Ready" };
            statusStrip.Items.Add(lblStatus);

            this.Controls.Add(gridFiles);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
            this.Controls.Add(statusStrip);
        }

        private Button CreateActionButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Width = 80,
                Height = 30,
                BackColor = Color.FromArgb(50, 50, 50),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White
            };
        }

        // =========================================================
        // 2. FILE SYSTEM LOGIC
        // =========================================================
        private void LoadDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    MessageBox.Show("Directory does not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentPath = path;
                txtPath.Text = currentPath;
                gridFiles.Rows.Clear();

                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);

                foreach (var dir in dirInfo.GetDirectories())
                {
                    int rowIndex = gridFiles.Rows.Add("📁 " + dir.Name, "Folder", "<DIR>", dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    gridFiles.Rows[rowIndex].Tag = dir.FullName;
                }

                foreach (var file in dirInfo.GetFiles())
                {
                    string sizeStr = FormatSize(file.Length);
                    int rowIndex = gridFiles.Rows.Add("📄 " + file.Name, "File", sizeStr, file.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    gridFiles.Rows[rowIndex].Tag = file.FullName;
                }

                lblStatus.Text = $"Items: {gridFiles.Rows.Count} | Path: {currentPath}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Access Denied or Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int i = 0;
            while (size >= 1024 && i < 4) { size /= 1024; i++; }
            return $"{size:0.##} {units[i]}";
        }

        private void GoUp()
        {
            DirectoryInfo parent = Directory.GetParent(currentPath);
            if (parent != null) LoadDirectory(parent.FullName);
        }

        private void OpenSelectedItem()
        {
            if (gridFiles.SelectedRows.Count == 0) return;
            string fullPath = gridFiles.SelectedRows[0].Tag.ToString();

            if (Directory.Exists(fullPath))
            {
                LoadDirectory(fullPath);
            }
            else if (File.Exists(fullPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot open file: " + ex.Message);
                }
            }
        }

        private void CreateNewFile()
        {
            string name = Prompt("Enter new file name:", "Create File");
            if (string.IsNullOrWhiteSpace(name)) return;

            string path = Path.Combine(currentPath, name);
            try
            {
                if (!File.Exists(path))
                {
                    File.Create(path).Close();
                    LoadDirectory(currentPath);
                }
                else MessageBox.Show("File already exists!");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void CreateNewFolder()
        {
            string name = Prompt("Enter new folder name:", "Create Folder");
            if (string.IsNullOrWhiteSpace(name)) return;

            string path = Path.Combine(currentPath, name);
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                    LoadDirectory(currentPath);
                }
                else MessageBox.Show("Folder already exists!");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DeleteSelected()
        {
            if (gridFiles.SelectedRows.Count == 0) return;

            string fullPath = gridFiles.SelectedRows[0].Tag.ToString();
            string fileName = Path.GetFileName(fullPath);

            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{fileName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Directory.Exists(fullPath)) Directory.Delete(fullPath, true);
                    else if (File.Exists(fullPath)) File.Delete(fullPath);
                    LoadDirectory(currentPath);
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void RenameSelected()
        {
            if (gridFiles.SelectedRows.Count == 0) return;

            string oldPath = gridFiles.SelectedRows[0].Tag.ToString();
            string oldName = Path.GetFileName(oldPath);
            string newName = Prompt("Enter new name:", "Rename");

            if (string.IsNullOrWhiteSpace(newName) || newName == oldName) return;

            string newPath = Path.Combine(currentPath, newName);
            try
            {
                if (Directory.Exists(oldPath)) Directory.Move(oldPath, newPath);
                else if (File.Exists(oldPath)) File.Move(oldPath, newPath);
                LoadDirectory(currentPath);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void CopySelected()
        {
            if (gridFiles.SelectedRows.Count == 0) return;

            string sourcePath = gridFiles.SelectedRows[0].Tag.ToString();
            string destInput = Prompt("Enter destination path (or folder to copy into):", "Copy");
            if (string.IsNullOrWhiteSpace(destInput)) return;

            string destPath = Path.IsPathRooted(destInput) ? destInput : Path.Combine(currentPath, destInput);

            if (Directory.Exists(sourcePath) &&
                (sourcePath.Equals(destPath, StringComparison.OrdinalIgnoreCase) ||
                destPath.StartsWith(sourcePath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Cannot copy a folder into itself.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Directory.Exists(destPath))
            {
                destPath = Path.Combine(destPath, Path.GetFileName(sourcePath));
            }

            if (File.Exists(destPath) || Directory.Exists(destPath))
            {
                DialogResult res = MessageBox.Show($"'{Path.GetFileName(destPath)}' already exists. Overwrite?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.No) return;

                try
                {
                    if (Directory.Exists(destPath)) Directory.Delete(destPath, true);
                    else if (File.Exists(destPath)) File.Delete(destPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not overwrite existing item: " + ex.Message);
                    return;
                }
            }

            try
            {
                if (Directory.Exists(sourcePath)) CopyDirectory(sourcePath, destPath);
                else if (File.Exists(sourcePath)) File.Copy(sourcePath, destPath, true);
                LoadDirectory(currentPath);
            }
            catch (Exception ex) { MessageBox.Show("Copy failed: " + ex.Message); }
        }

        private void MoveSelected()
        {
            if (gridFiles.SelectedRows.Count == 0) return;

            string sourcePath = gridFiles.SelectedRows[0].Tag.ToString();
            string destInput = Prompt("Enter destination path (or folder to move into):", "Move");
            if (string.IsNullOrWhiteSpace(destInput)) return;

            string destPath = Path.IsPathRooted(destInput) ? destInput : Path.Combine(currentPath, destInput);

            if (Directory.Exists(sourcePath) &&
                (sourcePath.Equals(destPath, StringComparison.OrdinalIgnoreCase) ||
                destPath.StartsWith(sourcePath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Cannot move a folder into itself.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Directory.Exists(destPath))
            {
                destPath = Path.Combine(destPath, Path.GetFileName(sourcePath));
            }

            if (File.Exists(destPath) || Directory.Exists(destPath))
            {
                DialogResult res = MessageBox.Show($"'{Path.GetFileName(destPath)}' already exists. Overwrite?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.No) return;

                try
                {
                    if (Directory.Exists(destPath)) Directory.Delete(destPath, true);
                    else if (File.Exists(destPath)) File.Delete(destPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not overwrite existing item: " + ex.Message);
                    return;
                }
            }

            try
            {
                if (Directory.Exists(sourcePath))
                {
                    try { Directory.Move(sourcePath, destPath); }
                    catch
                    {
                        CopyDirectory(sourcePath, destPath);
                        Directory.Delete(sourcePath, true);
                    }
                }
                else if (File.Exists(sourcePath))
                {
                    try { File.Move(sourcePath, destPath); }
                    catch
                    {
                        File.Copy(sourcePath, destPath, true);
                        File.Delete(sourcePath);
                    }
                }
                LoadDirectory(currentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Move failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFileInfo()
        {
            if (gridFiles.SelectedRows.Count == 0) return;

            string fullPath = gridFiles.SelectedRows[0].Tag.ToString();
            string fileName = Path.GetFileName(fullPath);

            string info = $"Name: {fileName}\n";
            info += $"Path: {fullPath}\n";
            info += $"Type: {(Directory.Exists(fullPath) ? "Directory" : "File")}\n";

            if (File.Exists(fullPath))
            {
                FileInfo fi = new FileInfo(fullPath);
                info += $"Size: {FormatSize(fi.Length)} ({fi.Length} bytes)\n";
                info += $"Modified: {fi.LastWriteTime}\n";
                info += $"Created: {fi.CreationTime}";
            }
            else if (Directory.Exists(fullPath))
            {
                DirectoryInfo di = new DirectoryInfo(fullPath);
                info += $"Modified: {di.LastWriteTime}\n";
                info += $"Created: {di.CreationTime}";
            }

            MessageBox.Show(info, "File Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =========================================================
        // 3. UTILITY FUNCTIONS
        // =========================================================

        private string Prompt(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 260, Width = 100, Top = 80, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(50, 50, 50), FlatStyle = FlatStyle.Flat };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            }
            foreach (string folder in Directory.GetDirectories(sourceDir))
            {
                CopyDirectory(folder, Path.Combine(destDir, Path.GetFileName(folder)));
            }
        }
    }
}