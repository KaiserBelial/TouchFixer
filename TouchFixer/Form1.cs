namespace TouchFixer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "TouchFixer";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Context Menu
            ContextMenuStrip trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Enable/Disable");
            trayMenu.Items.Add("-");

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += OnExitClicked;
            trayMenu.Items.Add(exitItem);

            // Tray Icon
            NotifyIcon trayIcon = new NotifyIcon();
            trayIcon.Text = "TouchFixer";
            trayIcon.Icon = SystemIcons.Application;
            trayIcon.Visible = true;
            trayIcon.ContextMenuStrip = trayMenu;
        }

        private void OnExitClicked(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
