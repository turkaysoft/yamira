using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Yamira.Properties;
namespace Yamira
{
    partial class YamiraMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainToolTip = new ToolTip(this.components);
            this.Panel_BG = new Panel();
            this.DataMainTable = new DataGridView();
            this.Panel_Right = new Panel();
            this.BtnActiveProtect = new TSCustomButton();
            this.BtnDisabledProtect = new TSCustomButton();
            this.BtnFormatNTFS = new TSCustomButton();
            this.Label_NotUSB = new TSCustomLabel();
            this.HeaderMenu.SuspendLayout();
            this.Panel_BG.SuspendLayout();
            ((ISupportInitialize)(this.DataMainTable)).BeginInit();
            this.Panel_Right.SuspendLayout();
            this.SuspendLayout();
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(196, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(196, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(196, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(196, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check for Updates";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // Panel_BG
            // 
            this.Panel_BG.Controls.Add(this.DataMainTable);
            this.Panel_BG.Controls.Add(this.Panel_Right);
            this.Panel_BG.Dock = DockStyle.Fill;
            this.Panel_BG.Location = new Point(0, 24);
            this.Panel_BG.Name = "Panel_BG";
            this.Panel_BG.Padding = new Padding(5);
            this.Panel_BG.Size = new Size(1008, 577);
            this.Panel_BG.TabIndex = 1;
            // 
            // DataMainTable
            // 
            this.DataMainTable.AllowUserToAddRows = false;
            this.DataMainTable.AllowUserToDeleteRows = false;
            this.DataMainTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.DataMainTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DataMainTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.DataMainTable.BackgroundColor = Color.White;
            this.DataMainTable.BorderStyle = BorderStyle.None;
            this.DataMainTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Crimson;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.Crimson;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.DataMainTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataMainTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataMainTable.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.Crimson;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.DataMainTable.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataMainTable.Dock = DockStyle.Fill;
            this.DataMainTable.EnableHeadersVisualStyles = false;
            this.DataMainTable.GridColor = Color.Gray;
            this.DataMainTable.Location = new Point(5, 5);
            this.DataMainTable.MultiSelect = false;
            this.DataMainTable.Name = "DataMainTable";
            this.DataMainTable.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Crimson;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.DataMainTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DataMainTable.RowHeadersVisible = false;
            this.DataMainTable.ScrollBars = ScrollBars.Vertical;
            this.DataMainTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DataMainTable.Size = new Size(748, 567);
            this.DataMainTable.TabIndex = 0;
            // 
            // Panel_Right
            // 
            this.Panel_Right.BackColor = Color.White;
            this.Panel_Right.Controls.Add(this.BtnActiveProtect);
            this.Panel_Right.Controls.Add(this.BtnDisabledProtect);
            this.Panel_Right.Controls.Add(this.BtnFormatNTFS);
            this.Panel_Right.Controls.Add(this.Label_NotUSB);
            this.Panel_Right.Dock = DockStyle.Right;
            this.Panel_Right.Location = new Point(753, 5);
            this.Panel_Right.Name = "Panel_Right";
            this.Panel_Right.Padding = new Padding(5, 0, 0, 0);
            this.Panel_Right.Size = new Size(250, 567);
            this.Panel_Right.TabIndex = 1;
            // 
            // BtnActiveProtect
            // 
            this.BtnActiveProtect.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.BtnActiveProtect.BackColor = Color.Crimson;
            this.BtnActiveProtect.BackgroundColor = Color.Crimson;
            this.BtnActiveProtect.BorderColor = Color.Crimson;
            this.BtnActiveProtect.BorderRadius = 10;
            this.BtnActiveProtect.BorderSize = 0;
            this.BtnActiveProtect.Cursor = Cursors.Hand;
            this.BtnActiveProtect.FlatAppearance.BorderSize = 0;
            this.BtnActiveProtect.FlatStyle = FlatStyle.Flat;
            this.BtnActiveProtect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BtnActiveProtect.ForeColor = Color.White;
            this.BtnActiveProtect.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnActiveProtect.Location = new Point(5, 0);
            this.BtnActiveProtect.Margin = new Padding(0);
            this.BtnActiveProtect.Name = "BtnActiveProtect";
            this.BtnActiveProtect.Padding = new Padding(5, 0, 5, 0);
            this.BtnActiveProtect.Size = new Size(245, 35);
            this.BtnActiveProtect.TabIndex = 0;
            this.BtnActiveProtect.Text = "Korumayı Aç";
            this.BtnActiveProtect.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnActiveProtect.TextColor = Color.White;
            this.BtnActiveProtect.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnActiveProtect.UseVisualStyleBackColor = false;
            this.BtnActiveProtect.Click += new EventHandler(this.BtnActiveProtect_Click);
            // 
            // BtnDisabledProtect
            // 
            this.BtnDisabledProtect.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.BtnDisabledProtect.BackColor = Color.Crimson;
            this.BtnDisabledProtect.BackgroundColor = Color.Crimson;
            this.BtnDisabledProtect.BorderColor = Color.Crimson;
            this.BtnDisabledProtect.BorderRadius = 10;
            this.BtnDisabledProtect.BorderSize = 0;
            this.BtnDisabledProtect.Cursor = Cursors.Hand;
            this.BtnDisabledProtect.FlatAppearance.BorderSize = 0;
            this.BtnDisabledProtect.FlatStyle = FlatStyle.Flat;
            this.BtnDisabledProtect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BtnDisabledProtect.ForeColor = Color.White;
            this.BtnDisabledProtect.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnDisabledProtect.Location = new Point(5, 42);
            this.BtnDisabledProtect.Margin = new Padding(0, 7, 0, 0);
            this.BtnDisabledProtect.Name = "BtnDisabledProtect";
            this.BtnDisabledProtect.Padding = new Padding(5, 0, 5, 0);
            this.BtnDisabledProtect.Size = new Size(245, 35);
            this.BtnDisabledProtect.TabIndex = 1;
            this.BtnDisabledProtect.Text = "Korumayı Kaldır";
            this.BtnDisabledProtect.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnDisabledProtect.TextColor = Color.White;
            this.BtnDisabledProtect.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnDisabledProtect.UseVisualStyleBackColor = false;
            this.BtnDisabledProtect.Click += new EventHandler(this.BtnDisabledProtect_Click);
            // 
            // BtnFormatNTFS
            // 
            this.BtnFormatNTFS.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.BtnFormatNTFS.BackColor = Color.Crimson;
            this.BtnFormatNTFS.BackgroundColor = Color.Crimson;
            this.BtnFormatNTFS.BorderColor = Color.Crimson;
            this.BtnFormatNTFS.BorderRadius = 10;
            this.BtnFormatNTFS.BorderSize = 0;
            this.BtnFormatNTFS.Cursor = Cursors.Hand;
            this.BtnFormatNTFS.FlatAppearance.BorderSize = 0;
            this.BtnFormatNTFS.FlatStyle = FlatStyle.Flat;
            this.BtnFormatNTFS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BtnFormatNTFS.ForeColor = Color.White;
            this.BtnFormatNTFS.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnFormatNTFS.Location = new Point(5, 84);
            this.BtnFormatNTFS.Margin = new Padding(0, 7, 0, 0);
            this.BtnFormatNTFS.Name = "BtnFormatNTFS";
            this.BtnFormatNTFS.Padding = new Padding(5, 0, 5, 0);
            this.BtnFormatNTFS.Size = new Size(245, 35);
            this.BtnFormatNTFS.TabIndex = 2;
            this.BtnFormatNTFS.Text = "NTFS Formatla";
            this.BtnFormatNTFS.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnFormatNTFS.TextColor = Color.White;
            this.BtnFormatNTFS.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnFormatNTFS.UseVisualStyleBackColor = false;
            this.BtnFormatNTFS.Click += new EventHandler(this.BtnFormatNTFS_Click);
            // 
            // Label_NotUSB
            // 
            this.Label_NotUSB.BackColor = Color.WhiteSmoke;
            this.Label_NotUSB.BorderRadius = 10;
            this.Label_NotUSB.Dock = DockStyle.Bottom;
            this.Label_NotUSB.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.Label_NotUSB.ImageAlign = ContentAlignment.TopCenter;
            this.Label_NotUSB.Location = new Point(5, 417);
            this.Label_NotUSB.Margin = new Padding(3);
            this.Label_NotUSB.Name = "Label_NotUSB";
            this.Label_NotUSB.Padding = new Padding(5);
            this.Label_NotUSB.Size = new Size(245, 150);
            this.Label_NotUSB.TabIndex = 3;
            this.Label_NotUSB.Text = "Herhangi bir USB depolama aygıtı tespit edilemedi.";
            this.Label_NotUSB.TextAlign = ContentAlignment.MiddleCenter;
            this.Label_NotUSB.Visible = false;
            // 
            // YamiraMain
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.Panel_BG);
            this.Controls.Add(this.HeaderMenu);
            this.DoubleBuffered = true;
            this.Icon = Resources.YamiraLogo;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "YamiraMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Yamira";
            this.FormClosing += new FormClosingEventHandler(this.Yamira_FormClosing);
            this.Load += new EventHandler(this.Yamira_Load);
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.Panel_BG.ResumeLayout(false);
            ((ISupportInitialize)(this.DataMainTable)).EndInit();
            this.Panel_Right.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolTip MainToolTip;
        private Panel Panel_BG;
        private Panel Panel_Right;
        private DataGridView DataMainTable;
        private TSCustomButton BtnDisabledProtect;
        private TSCustomButton BtnActiveProtect;
        private TSCustomButton BtnFormatNTFS;
        private TSCustomLabel Label_NotUSB;
        private ToolStripMenuItem donateToolStripMenuItem;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
    }
}

