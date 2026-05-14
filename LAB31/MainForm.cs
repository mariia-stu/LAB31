using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB31
{
    public class MainForm : Form
    {
        private ProcessService processService;
        private List<ProcessInfo> currentProcesses;

        private ListView processList;
        private RichTextBox txtDetails;

        private Button btnRefresh;
        private Button btnExport;
        private Button btnInfo;
        private Button btnThreads;
        private Button btnModules;
        private Button btnCloseWindow;
        private Button btnKill;

        private TextBox txtSearch;

        private ContextMenuStrip processMenu;
        private ToolStripMenuItem menuInfo;
        private ToolStripMenuItem menuThreads;
        private ToolStripMenuItem menuModules;
        private ToolStripMenuItem menuCloseWindow;
        private ToolStripMenuItem menuKill;

        private Label lblStatus;

        public MainForm()
        {
            processService = new ProcessService();
            currentProcesses = new List<ProcessInfo>();

            BuildForm();
            LoadProcesses();
        }

        private void BuildForm()
        {
            Text = "Менеджер процесів";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 720);
            MinimumSize = new Size(1050, 620);
            BackColor = Color.FromArgb(240, 244, 255);
            Font = new Font("Segoe UI", 10F);

            Label title = new Label();
            title.Text = "Менеджер процесів";
            title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 55, 100);
            title.Location = new Point(20, 15);
            title.Size = new Size(420, 35);

            GroupBox topBox = new GroupBox();
            topBox.Text = "Керування";
            topBox.Location = new Point(20, 60);
            topBox.Size = new Size(1140, 85);
            topBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Label lblSearch = new Label();
            lblSearch.Text = "Пошук:";
            lblSearch.Location = new Point(20, 35);
            lblSearch.Size = new Size(60, 25);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(85, 32);
            txtSearch.Size = new Size(230, 28);
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnRefresh = MakeButton("Оновити", 340, 30, Color.FromArgb(65, 105, 225));
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Click += btnRefresh_Click;

            btnExport = MakeButton("Експорт", 455, 30, Color.FromArgb(106, 90, 205));
            btnExport.Size = new Size(100, 32);
            btnExport.Click += btnExport_Click;

            btnInfo = MakeButton("Інформація", 580, 30, Color.FromArgb(60, 179, 113));
            btnInfo.Size = new Size(110, 32);
            btnInfo.Click += btnInfo_Click;

            btnThreads = MakeButton("Потоки", 705, 30, Color.FromArgb(60, 179, 113));
            btnThreads.Size = new Size(95, 32);
            btnThreads.Click += btnThreads_Click;

            btnModules = MakeButton("Модулі", 815, 30, Color.FromArgb(60, 179, 113));
            btnModules.Size = new Size(95, 32);
            btnModules.Click += btnModules_Click;

            btnCloseWindow = MakeButton("Закрити вікно", 925, 30, Color.FromArgb(255, 140, 0));
            btnCloseWindow.Size = new Size(120, 32);
            btnCloseWindow.Click += btnCloseWindow_Click;

            btnKill = MakeButton("Зупинити", 1060, 30, Color.FromArgb(220, 80, 80));
            btnKill.Size = new Size(95, 32);
            btnKill.Click += btnKill_Click;

            topBox.Controls.Add(lblSearch);
            topBox.Controls.Add(txtSearch);
            topBox.Controls.Add(btnRefresh);
            topBox.Controls.Add(btnExport);
            topBox.Controls.Add(btnInfo);
            topBox.Controls.Add(btnThreads);
            topBox.Controls.Add(btnModules);
            topBox.Controls.Add(btnCloseWindow);
            topBox.Controls.Add(btnKill);

            GroupBox listBox = new GroupBox();
            listBox.Text = "Запущені процеси";
            listBox.Location = new Point(20, 160);
            listBox.Size = new Size(680, 500);
            listBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            processList = new ListView();
            processList.Location = new Point(15, 30);
            processList.Size = new Size(650, 450);
            processList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            processList.View = View.Details;
            processList.FullRowSelect = true;
            processList.GridLines = true;
            processList.MultiSelect = false;
            processList.Columns.Add("Id", 80);
            processList.Columns.Add("Назва", 170);
            processList.Columns.Add("Пам'ять", 110);
            processList.Columns.Add("Вірт. пам'ять", 120);
            processList.Columns.Add("Потоки", 80);
            processList.Columns.Add("Час запуску", 170);
            processList.SelectedIndexChanged += processList_SelectedIndexChanged;
            processList.DoubleClick += processList_DoubleClick;

            CreateContextMenu();
            processList.ContextMenuStrip = processMenu;

            listBox.Controls.Add(processList);

            GroupBox detailsBox = new GroupBox();
            detailsBox.Text = "Інформація";
            detailsBox.Location = new Point(720, 160);
            detailsBox.Size = new Size(440, 500);
            detailsBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            txtDetails = new RichTextBox();
            txtDetails.Location = new Point(15, 30);
            txtDetails.Size = new Size(410, 450);
            txtDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDetails.ReadOnly = true;
            txtDetails.Font = new Font("Consolas", 9F);
            txtDetails.BackColor = Color.White;

            detailsBox.Controls.Add(txtDetails);

            lblStatus = new Label();
            lblStatus.Text = "Стан: список процесів завантажено.";
            lblStatus.Location = new Point(25, 675);
            lblStatus.Size = new Size(1000, 25);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = Color.FromArgb(60, 60, 60);

            Controls.Add(title);
            Controls.Add(topBox);
            Controls.Add(listBox);
            Controls.Add(detailsBox);
            Controls.Add(lblStatus);
        }

        private Button MakeButton(string text, int x, int y, Color color)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(90, 32);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;

            return button;
        }

        private void CreateContextMenu()
        {
            processMenu = new ContextMenuStrip();

            menuInfo = new ToolStripMenuItem("Інформація про процес");
            menuThreads = new ToolStripMenuItem("Потоки процесу");
            menuModules = new ToolStripMenuItem("Модулі процесу");
            menuCloseWindow = new ToolStripMenuItem("Закрити головне вікно");
            menuKill = new ToolStripMenuItem("Зупинити процес");

            menuInfo.Click += btnInfo_Click;
            menuThreads.Click += btnThreads_Click;
            menuModules.Click += btnModules_Click;
            menuCloseWindow.Click += btnCloseWindow_Click;
            menuKill.Click += btnKill_Click;

            processMenu.Items.Add(menuInfo);
            processMenu.Items.Add(menuThreads);
            processMenu.Items.Add(menuModules);
            processMenu.Items.Add(new ToolStripSeparator());
            processMenu.Items.Add(menuCloseWindow);
            processMenu.Items.Add(menuKill);
        }

        private void LoadProcesses()
        {
            try
            {
                currentProcesses = processService.GetProcesses();
                FillProcessList(currentProcesses);

                lblStatus.Text = "Стан: завантажено процесів: " + currentProcesses.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося отримати список процесів: " + ex.Message);
            }
        }

        private void FillProcessList(List<ProcessInfo> processes)
        {
            processList.Items.Clear();

            foreach (ProcessInfo process in processes)
            {
                ListViewItem item = new ListViewItem(process.Id.ToString());

                item.SubItems.Add(process.Name);
                item.SubItems.Add(processService.FormatSize(process.Memory));
                item.SubItems.Add(processService.FormatSize(process.VirtualMemory));
                item.SubItems.Add(process.ThreadCount.ToString());
                item.SubItems.Add(process.StartTime);

                item.Tag = process.Id;

                processList.Items.Add(item);
            }
        }

        private int GetSelectedProcessId()
        {
            if (processList.SelectedItems.Count == 0)
                return -1;

            return Convert.ToInt32(processList.SelectedItems[0].Tag);
        }

        private string GetSelectedProcessName()
        {
            if (processList.SelectedItems.Count == 0)
                return "";

            return processList.SelectedItems[0].SubItems[1].Text;
        }

        private void ShowMainInfo()
        {
            int processId = GetSelectedProcessId();

            if (processId < 0)
            {
                MessageBox.Show("Виберіть процес.");
                return;
            }

            try
            {
                txtDetails.Text = processService.GetMainInfo(processId);
                lblStatus.Text = "Стан: показано інформацію про процес " + processId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося отримати інформацію про процес: " + ex.Message);
            }
        }

        private void ShowThreadsInfo()
        {
            int processId = GetSelectedProcessId();

            if (processId < 0)
            {
                MessageBox.Show("Виберіть процес.");
                return;
            }

            try
            {
                txtDetails.Text = processService.GetThreadsInfo(processId);
                lblStatus.Text = "Стан: показано потоки процесу " + processId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося отримати потоки процесу: " + ex.Message);
            }
        }

        private void ShowModulesInfo()
        {
            int processId = GetSelectedProcessId();

            if (processId < 0)
            {
                MessageBox.Show("Виберіть процес.");
                return;
            }

            try
            {
                txtDetails.Text = processService.GetModulesInfo(processId);
                lblStatus.Text = "Стан: показано модулі процесу " + processId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося отримати модулі процесу: " + ex.Message);
            }
        }

        private void KillSelectedProcess()
        {
            int processId = GetSelectedProcessId();

            if (processId < 0)
            {
                MessageBox.Show("Виберіть процес.");
                return;
            }

            string name = GetSelectedProcessName();

            DialogResult result = MessageBox.Show(
                "Зупинити процес?\n\nId: " + processId + "\nНазва: " + name,
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                processService.KillProcess(processId);
                lblStatus.Text = "Стан: процес " + processId + " зупинено.";
                LoadProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зупинити процес: " + ex.Message);
            }
        }

        private void CloseSelectedWindow()
        {
            int processId = GetSelectedProcessId();

            if (processId < 0)
            {
                MessageBox.Show("Виберіть процес.");
                return;
            }

            string name = GetSelectedProcessName();

            DialogResult result = MessageBox.Show(
                "Закрити головне вікно процесу?\n\nId: " + processId + "\nНазва: " + name,
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                processService.CloseMainWindow(processId);
                lblStatus.Text = "Стан: надіслано команду закриття вікна процесу.";
                LoadProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося закрити головне вікно: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Текстовий файл (*.txt)|*.txt";
            dialog.FileName = "processes.txt";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ProcessExport.SaveToFile(dialog.FileName, currentProcesses, processService);
                MessageBox.Show("Список процесів експортовано.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося експортувати список процесів: " + ex.Message);
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            ShowMainInfo();
        }

        private void btnThreads_Click(object sender, EventArgs e)
        {
            ShowThreadsInfo();
        }

        private void btnModules_Click(object sender, EventArgs e)
        {
            ShowModulesInfo();
        }

        private void btnCloseWindow_Click(object sender, EventArgs e)
        {
            CloseSelectedWindow();
        }

        private void btnKill_Click(object sender, EventArgs e)
        {
            KillSelectedProcess();
        }

        private void processList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (processList.SelectedItems.Count == 0)
                return;

            ShowMainInfo();
        }

        private void processList_DoubleClick(object sender, EventArgs e)
        {
            ShowMainInfo();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(search))
            {
                FillProcessList(currentProcesses);
                return;
            }

            List<ProcessInfo> filtered = new List<ProcessInfo>();

            foreach (ProcessInfo process in currentProcesses)
            {
                if (process.Name.ToLower().Contains(search) ||
                    process.Id.ToString().Contains(search))
                {
                    filtered.Add(process);
                }
            }

            FillProcessList(filtered);
        }
    }
}