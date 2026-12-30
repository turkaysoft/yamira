// ======================================================================================================
// Yamira - USB Drive Protection Software
// © Copyright 2024-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/yamira
// ======================================================================================================

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
using Yamira.Properties;
// TS MODULES
using static Yamira.TSModules;
using FormsTimer = global::System.Windows.Forms.Timer;

namespace Yamira
{
    public partial class YamiraMain : Form
    {
        public YamiraMain()
        {
            InitializeComponent();
            //
            for (int i = 0; i < 7; i++) { DataMainTable.Columns.Add("y_data", "Data"); }
            DataMainTable.Columns[6].Visible = false;
            TSDpiHelper.ScaleDataGridView(DataMainTable, new[] { 95, 200, 100, 90, 90, 150 }, 32);
            //
            foreach (DataGridViewColumn DataTable in DataMainTable.Columns)
            {
                DataTable.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            // LANGUAGE SET TAGS
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            //
            usbRefreshTimer.Interval = 350;
            usbRefreshTimer.Tick += (sender, args) => { usbRefreshTimer.Stop(); LoadUSBDrives(false); };
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path, default_create_folder = "TSProtectionSystem";
        public static int theme, themeSystem, startup_status;
        // USB STATUS INDICATOR
        // ======================================================================================================
        private ManagementEventWatcher TSUSBIndicator = null;
        private volatile bool isTSUSBIndicatorDispose = false;
        // UI COLORS
        // ======================================================================================================
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }

        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine()
        {
            try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
            // DOUBLE BUFFERS
            // ======================================================================================================
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, DataMainTable, new object[] { true });
            // THEME - LANG - VIEW MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            if (string.IsNullOrEmpty(lang_mode) || !languageFiles.TryGetValue(lang_mode, out var savedLanguage) || !savedLanguage.fileExists) lang_mode = "en";
            var (langResource, selectedMenuItem, _) = languageFiles[lang_mode];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
        }
        // LOAD USB DRIVES
        // ======================================================================================================
        private bool volumeOperationInProgress, usbScanInProgress, usbScanPending, usbScanPendingNotify;
        private int usbEventQueued;
        private readonly FormsTimer usbRefreshTimer = new FormsTimer();

        private async void LoadUSBDrives(bool notifyErrors = true)
        {
            if (string.IsNullOrEmpty(lang_path) || Program.virtualization_mode || IsDisposed || Disposing || isTSUSBIndicatorDispose)
                return;
            if (volumeOperationInProgress || usbScanInProgress)
            {
                usbScanPending = true;
                usbScanPendingNotify |= notifyErrors;
                return;
            }

            usbScanInProgress = true;
            string folderName = default_create_folder;
            try
            {
                // Native disk queries and NTFS ACL reads can be slow or time out.
                var targets = await Task.Run(() => YamiraVolumeTarget.List()
                    .Select(target => (target, state: YamiraPortableProtection.GetState(target, folderName))).ToList());
                if (IsDisposed || Disposing || isTSUSBIndicatorDispose) return;
                if (volumeOperationInProgress || usbScanPending) { usbScanPending = true; return; }

                var selected = DataMainTable.SelectedRows.Count == 1
                    ? DataMainTable.SelectedRows[0].Tag as YamiraVolumeTarget : null;
                var language = new TSGetLangs(lang_path);
                bool sameRows = targets.Count == DataMainTable.Rows.Count;
                if (sameRows)
                    for (int i = 0; i < targets.Count; i++)
                        if (!targets[i].target.SameIdentity(DataMainTable.Rows[i].Tag as YamiraVolumeTarget)) { sameRows = false; break; }

                if (!sameRows) DataMainTable.Rows.Clear();
                int selectedIndex = -1;
                for (int i = 0; i < targets.Count; i++)
                {
                    var target = targets[i].target;
                    string deviceName = string.IsNullOrEmpty(target.Label) ? language.TSReadLangs("Yamira", "y_default_name") : target.Label;
                    string status = ProtectionStatusKey(target, targets[i].state);
                    var values = new object[] { target.RootPath, deviceName, target.FileSystem, TS_FormatSize(target.TotalSize),
                        TS_FormatSize(target.AvailableFreeSpace), language.TSReadLangs("Yamira", status), status };
                    if (!sameRows) DataMainTable.Rows.Add(values);
                    var row = DataMainTable.Rows[i];
                    if (sameRows)
                        for (int col = 0; col < values.Length; col++)
                            if (!Equals(row.Cells[col].Value, values[col])) row.Cells[col].Value = values[col];
                    row.Tag = target;
                    if (target.SameIdentity(selected)) selectedIndex = i;
                }
                if (!sameRows)
                {
                    DataMainTable.ClearSelection();
                    if (selectedIndex >= 0) DataMainTable.Rows[selectedIndex].Selected = true;
                }
                Label_NotUSB.Visible = targets.Count == 0;
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing || isTSUSBIndicatorDispose || volumeOperationInProgress) return;
                DataMainTable.Rows.Clear();
                Label_NotUSB.Visible = true;
                if (notifyErrors)
                {
                    var language = new TSGetLangs(lang_path);
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(language.TSReadLangs("Yamira", "y_default_error"), YamiraOperationException.Localize(ex, language)));
                }
            }
            finally
            {
                usbScanInProgress = false;
                if (usbScanPending && !volumeOperationInProgress && !IsDisposed && !Disposing && !isTSUSBIndicatorDispose)
                {
                    bool notify = usbScanPendingNotify;
                    usbScanPending = usbScanPendingNotify = false;
                    LoadUSBDrives(notify);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.R))
            {
                LoadUSBDrives();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RefreshAfterOperation()
        {
            // Any scan that began before a write is stale. Queue a new scan.
            usbScanPending = usbScanInProgress;
            usbScanPendingNotify = true;
            if (!usbScanInProgress) { usbScanPendingNotify = false; LoadUSBDrives(); }
        }

        private static string ProtectionStatusKey(YamiraVolumeTarget target, YamiraPortableProtection.ProtectionState state)
        {
            switch (state)
            {
                case YamiraPortableProtection.ProtectionState.Active: return "y_protect_status_active";
                case YamiraPortableProtection.ProtectionState.Recovery: return "y_protect_recovery";
                case YamiraPortableProtection.ProtectionState.Restricted: return "y_protect_restricted";
                case YamiraPortableProtection.ProtectionState.NotManaged:
                    return string.Equals(target.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase)
                        ? "y_protect_status_disabled" : "y_protect_not_supported";
                default: return "y_protect_unknown";
            }
        }

        private void VirtualizationModeData()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            DataMainTable.Rows.Add(@"F:\", "TS SanDisk Ultra Luxe", "FAT32", "29,7 GB", "14,2 GB", software_lang.TSReadLangs("Yamira", "y_protect_status_active"), true);
            DataMainTable.Rows.Add(@"G:\", "TS Samsung Bar Plus", "NTFS", "59,5 GB", "27,5 GB", software_lang.TSReadLangs("Yamira", "y_protect_status_active"), true);
            DataMainTable.Rows.Add(@"H:\", "TS Samsung Bar Plus", "NTFS", "119,1 GB", "58,6 GB", software_lang.TSReadLangs("Yamira", "y_protect_status_disabled"), false);
            DataMainTable.ClearSelection();
        }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            TSDpiHelper.ScaleDataGridView(DataMainTable, new[] { 95, 200, 100, 90, 90, 150 }, 32);
            TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        // LOAD
        // ======================================================================================================
        private void Yamira_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            HeaderMenu.Cursor = Cursors.Hand;
            // LOAD MODULE
            RunSoftwareEngine();
            ApplyDpiScaling();
            //
            if (!Program.virtualization_mode)
            {
                StartTSUSBIndicator();
                LoadUSBDrives();
            }
            else
            {
                VirtualizationModeData();
            }
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // BTN ACTIVE PROTECT
        // ======================================================================================================
        private async void BtnActiveProtect_Click(object sender, EventArgs e)
        {
            await ChangeProtectionAsync(true);
        }

        private async void BtnDisabledProtect_Click(object sender, EventArgs e)
        {
            await ChangeProtectionAsync(false);
        }

        private async Task ChangeProtectionAsync(bool apply)
        {
            if (volumeOperationInProgress || updaterLaunchInProgress || string.IsNullOrEmpty(lang_path) || Program.virtualization_mode) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            string L(string key) => software_lang.TSReadLangs("Yamira", key);
            var target = DataMainTable.SelectedRows.Count == 1 ? DataMainTable.SelectedRows[0].Tag as YamiraVolumeTarget : null;
            if (target == null)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, L("y_process_start_info"));
                return;
            }

            volumeOperationInProgress = true;
            BtnActiveProtect.Enabled = BtnDisabledProtect.Enabled = BtnFormatNTFS.Enabled = false;
            try
            {
                try { await Task.Run(() => YamiraVolumeTarget.RequireCurrent(target)); }
                catch (IOException ex) { throw new YamiraOperationException("y_usb_target_changed", ex); }

                if (!string.Equals(target.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L("y_not_ntfs_file_system"));
                    return;
                }
                var current = await Task.Run(() => YamiraPortableProtection.GetState(target, default_create_folder));
                if (apply && current != YamiraPortableProtection.ProtectionState.NotManaged)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L(ProtectionStatusKey(target, current)));
                    return;
                }
                if (!apply && current != YamiraPortableProtection.ProtectionState.Active && current != YamiraPortableProtection.ProtectionState.Recovery)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L(ProtectionStatusKey(target, current)));
                    return;
                }
                if (target.IsReadOnly)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L("y_protect_restricted"));
                    return;
                }

                string label = string.Concat((target.Label ?? "").Where(c => !char.IsControl(c) &&
                    char.GetUnicodeCategory(c) != UnicodeCategory.Format));
                if (string.IsNullOrWhiteSpace(label)) label = L("y_default_name");
                string identity = $"{target.RootPath} ({label})  /  {target.Serial:X8}";
                string confirmation = identity + "\r\n\r\n" + L(apply ? "y_protect_on_info" : "y_protect_off_info");
                if (MessageBox.Show(this, confirmation, Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                BtnActiveProtect.Enabled = BtnDisabledProtect.Enabled = BtnFormatNTFS.Enabled = false;
                string folderName = default_create_folder;
                await Task.Run(() =>
                {
                    if (apply) YamiraPortableProtection.Protect(target, folderName);
                    else YamiraPortableProtection.Remove(target, folderName);
                });
                if (apply)
                {
                    string writableFolder = Path.Combine(target.RootPath, folderName);
                    var open = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(L("y_process_success"), identity, "\n\n", writableFolder, "\n\n"));
                    if (open == DialogResult.Yes)
                    {
                        try
                        {
                            YamiraVolumeTarget.RequireCurrent(target, true);
                            Process.Start(writableFolder);
                        }
                        catch (Exception ex)
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(L("y_default_error"), YamiraOperationException.Localize(ex, software_lang)));
                        }
                    }
                }
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, string.Format(L("y_process_disabled_success"), target.RootPath, label));
                }
            }
            catch (Exception ex)
            {
                string intro = L(apply ? "y_protect_open_failed" : "y_protect_close_failed");
                TS_MessageBoxEngine.TS_MessageBox(this, 3, intro + "\r\n\r\n" + YamiraOperationException.Localize(ex, software_lang));
            }
            finally
            {
                volumeOperationInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    BtnActiveProtect.Enabled = BtnDisabledProtect.Enabled = BtnFormatNTFS.Enabled = true;
                    RefreshAfterOperation();
                }
            }
        }

        // NTFS FORMAT BTN
        // ======================================================================================================
        private async void BtnFormatNTFS_Click(object sender, EventArgs e)
        {
            if (volumeOperationInProgress || updaterLaunchInProgress || string.IsNullOrEmpty(lang_path))
                return;

            TSGetLangs software_lang = new TSGetLangs(lang_path);
            YamiraVolumeTarget selected = DataMainTable.SelectedRows.Count == 1
                ? DataMainTable.SelectedRows[0].Tag as YamiraVolumeTarget
                : null;
            if (selected == null)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("Yamira", "y_process_start_info"));
                return;
            }

            string label = string.Concat((selected.Label ?? string.Empty)
                .Where(c => !char.IsControl(c) && char.GetUnicodeCategory(c) != UnicodeCategory.Format));
            string targetText = $"{selected.RootPath} [{label}] ({selected.FileSystem}){Environment.NewLine}{selected.VolumePath} / {selected.Serial:X8}";
            string formatTitle = software_lang.TSReadLangs("Yamira", "y_ntfs_format_title");
            const string newLabel = "TS_USB";

            volumeOperationInProgress = true;
            BtnActiveProtect.Enabled = BtnDisabledProtect.Enabled = BtnFormatNTFS.Enabled = false;
            try
            {
                await Task.Run(() => YamiraVolumeTarget.RequireCurrent(selected));
                if (selected.IsReadOnly)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("Yamira", "y_protect_restricted"));
                    return;
                }
                if (string.Equals(selected.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("Yamira", "y_not_ntfs_file_system_not"));
                    return;
                }

                string warning = string.Format(software_lang.TSReadLangs("Yamira", "y_ntfs_warning"), "\n\n", "\n\n");
                DialogResult answer = MessageBox.Show(this,
                    targetText + "\n\n" + warning + "\n\nNTFS / " + newLabel,
                    formatTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                    return;

                Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + formatTitle;
                await Task.Run(() => selected.WithExclusiveOperation(() => { FormatPinnedVolume(selected, newLabel); YamiraVolumeTarget.RefreshAfterFormat(selected); }));
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("Yamira", "y_ntfs_format_success"));
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(
                    software_lang.TSReadLangs("Yamira", "y_ntfs_format_error"), YamiraOperationException.Localize(ex, software_lang)));
            }
            finally
            {
                volumeOperationInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    Text = TS_VersionEngine.TS_SoftwareVersion(0);
                    BtnActiveProtect.Enabled = BtnDisabledProtect.Enabled = BtnFormatNTFS.Enabled = true;
                    RefreshAfterOperation();
                }
            }
        }

        private static void FormatPinnedVolume(YamiraVolumeTarget selected, string label)
        {
            const string volumePrefix = @"\\?\Volume{";
            const string volumeSuffix = @"}\";
            string path = selected.VolumePath;
            if (path == null || path.Length != volumePrefix.Length + 36 + volumeSuffix.Length ||
                !path.StartsWith(volumePrefix, StringComparison.OrdinalIgnoreCase) ||
                !path.EndsWith(volumeSuffix, StringComparison.Ordinal) ||
                !Guid.TryParseExact(path.Substring(volumePrefix.Length, 36), "D", out Guid volumeId) ||
                volumeId == Guid.Empty)
                throw new YamiraOperationException("y_error_format_target");

            // Resolve an exact volume GUID to the Storage provider's own instance key, never to a drive letter.
            // The outstanding method call stays bound to that instance even if the drive letter changes.
            const string storageNamespace = @"root\Microsoft\Windows\Storage";
            string escapedPath = path.Replace(@"\", @"\\");
            using (var searcher = new ManagementObjectSearcher(storageNamespace,
                "SELECT * FROM MSFT_Volume WHERE Path = '" + escapedPath + "'"))
            using (ManagementObjectCollection matches = searcher.Get())
            {
                if (matches.Count != 1)
                    throw new YamiraOperationException("y_error_format_target");

                foreach (ManagementObject volume in matches.Cast<ManagementObject>())
                {
                    using (volume)
                    {
                        if (!string.Equals(volume["Path"] as string, path, StringComparison.OrdinalIgnoreCase) ||
                            !(volume["DriveType"] is uint driveType) || (driveType != (uint)DriveType.Removable && driveType != (uint)DriveType.Fixed) ||
                            string.IsNullOrEmpty(volume["ObjectId"] as string) || string.IsNullOrEmpty(volume.Path.RelativePath))
                            throw new YamiraOperationException("y_error_format_target");

                        using (ManagementBaseObject parameters = volume.GetMethodParameters("Format"))
                        {
                            parameters["FileSystem"] = "NTFS";
                            parameters["FileSystemLabel"] = label;
                            parameters["Full"] = false;
                            parameters["Force"] = false;

                            InvokeConfirmedVolumeFormat(
                                () => YamiraVolumeTarget.RequireCurrent(selected),
                                () =>
                                {
                                    try
                                    {
                                        using (ManagementBaseObject result = volume.InvokeMethod("Format", parameters, null))
                                        {
                                            if (result != null && result["ReturnValue"] is uint code)
                                                return code;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        throw new YamiraOperationException("y_error_format_unconfirmed", ex);
                                    }
                                    throw new YamiraOperationException("y_error_format_unconfirmed");
                                });
                        }
                    }
                    return;
                }
            }
            throw new YamiraOperationException("y_error_format_target");
        }

        private static void InvokeConfirmedVolumeFormat(Action verify, Func<uint> format)
        {
            verify();
            uint status = format();
            if (status != 0)
                throw new YamiraOperationException("y_error_format_status", null, status);
        }

        // ======================================================================================================
        // USB STATUS INDICATOR
        private readonly object usbWatcherLock = new object();

        private static void StopUSBIndicator(ManagementEventWatcher watcher, EventArrivedEventHandler handler)
        {
            if (watcher == null) return;
            try { watcher.EventArrived -= handler; } catch { }
            try { watcher.Stop(); } catch { }
            try { watcher.Dispose(); } catch { }
        }

        private void StartTSUSBIndicator()
        {
            if (Program.virtualization_mode) return;
            _ = Task.Run(() =>
            {
                ManagementEventWatcher local = null;
                try
                {
                    if (isTSUSBIndicatorDispose) return;
                    var query = new WqlEventQuery("SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 2 OR EventType = 3");
                    local = new ManagementEventWatcher(query);
                    local.EventArrived += USBIndicator_EventArrived;
                    local.Start();
                    lock (usbWatcherLock)
                    {
                        if (!isTSUSBIndicatorDispose && TSUSBIndicator == null)
                        {
                            TSUSBIndicator = local;
                            local = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!isTSUSBIndicatorDispose && IsHandleCreated && !IsDisposed && !string.IsNullOrEmpty(lang_path))
                    {
                        try
                        {
                            BeginInvoke((MethodInvoker)(() =>
                            {
                                if (isTSUSBIndicatorDispose || IsDisposed || Disposing) return;
                                var software_lang = new TSGetLangs(lang_path);
                                TS_MessageBoxEngine.TS_MessageBox(this, 3,
                                    string.Format(software_lang.TSReadLangs("Yamira", "y_usb_indicator_error"), YamiraOperationException.Localize(ex, software_lang)));
                            }));
                        }
                        catch (InvalidOperationException) { }
                    }
                }
                finally
                {
                    StopUSBIndicator(local, USBIndicator_EventArrived);
                }
            });
        }

        private void USBIndicator_EventArrived(object sender, EventArrivedEventArgs e)
        {
            if (isTSUSBIndicatorDispose || !IsHandleCreated || IsDisposed || Disposing) return;
            if (Interlocked.Exchange(ref usbEventQueued, 1) != 0) return;
            try
            {
                BeginInvoke((MethodInvoker)(() =>
                {
                    Interlocked.Exchange(ref usbEventQueued, 0);
                    if (isTSUSBIndicatorDispose || IsDisposed || Disposing) return;
                    usbRefreshTimer.Stop();
                    usbRefreshTimer.Start();
                }));
            }
            catch (InvalidOperationException) { Interlocked.Exchange(ref usbEventQueued, 0); }
        }

        private void DisposeUSBIndicator()
        {
            ManagementEventWatcher watcher;
            lock (usbWatcherLock)
            {
                isTSUSBIndicatorDispose = true;
                watcher = TSUSBIndicator;
                TSUSBIndicator = null;
            }
            usbRefreshTimer.Stop();
            usbRefreshTimer.Dispose();
            _ = Task.Run(() => StopUSBIndicator(watcher, USBIndicator_EventArrived));
        }

        // THEME SETTINGS
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        // THEME SWAP
        // ======================================================================================================
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    // UI
                    TSImageRenderer(BtnActiveProtect, Resources.ct_secure_on_light, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnDisabledProtect, Resources.ct_secure_off_light, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnFormatNTFS, Resources.ct_ntfs_format_light, 18, ContentAlignment.MiddleLeft);
                }
                else if (theme == 0)
                {
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    // UI
                    TSImageRenderer(BtnActiveProtect, Resources.ct_secure_on_dark, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnDisabledProtect, Resources.ct_secure_off_dark, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnFormatNTFS, Resources.ct_ntfs_format_dark, 18, ContentAlignment.MiddleLeft);
                }
                //
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                // TOOLTIP
                MainToolTip.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainToolTip.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER MENU
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                // CONTENT BG
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                Panel_Right.BackColor = TS_ThemeEngine.ColorMode(Convert.ToInt32(theme), "TSBT_BGColor");
                // ALL BUTTON
                foreach (Control control in Panel_Right.Controls)
                {
                    if (control is Button button)
                    {
                        button.ForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFEColor");
                        button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                }
                // NOT USB DEVICE LABEL
                Label_NotUSB.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                Label_NotUSB.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                // DATA TABLE
                DataMainTable.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                DataMainTable.GridColor = TS_ThemeEngine.ColorMode(theme, "DataGridGridColor");
                DataMainTable.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                DataMainTable.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                DataMainTable.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderBGColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderBGColor");
                DataMainTable.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFEColor");
                DataMainTable.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderBGColor");
                DataMainTable.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFEColor");
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
        }
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // INITIAL VIEW
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // UPDATE CHECK
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                //
                DataMainTable.Columns[0].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_root_directory");
                DataMainTable.Columns[1].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_device_name");
                DataMainTable.Columns[2].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_file_system");
                DataMainTable.Columns[3].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_size");
                DataMainTable.Columns[4].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_freespace");
                DataMainTable.Columns[5].HeaderText = software_lang.TSReadLangs("Yamira", "y_dgv_protect_mode");
                //
                // DGV LAST ROW CHANGER
                if (DataMainTable.Rows.Count > 0)
                {
                    string protect_active = software_lang.TSReadLangs("Yamira", "y_protect_status_active");
                    string protect_disabled = software_lang.TSReadLangs("Yamira", "y_protect_status_disabled");
                    for (int i = 0; i < DataMainTable.Rows.Count; i++)
                    {
                        var row = DataMainTable.Rows[i];
                        object cellValue = row.Cells[6].Value;
                        if (cellValue is string statusKey)
                        {
                            row.Cells[5].Value = software_lang.TSReadLangs("Yamira", statusKey);
                        }
                        else if (cellValue is bool isActive)
                        {
                            row.Cells[5].Value = isActive ? protect_active : protect_disabled;
                        }
                    }
                }
                //
                BtnActiveProtect.Text = " " + software_lang.TSReadLangs("Yamira", "y_btn_protect_active");
                BtnDisabledProtect.Text = " " + software_lang.TSReadLangs("Yamira", "y_btn_protect_disabled");
                BtnFormatNTFS.Text = " " + software_lang.TSReadLangs("Yamira", "y_btn_ntfs_format");
                //
                Label_NotUSB.Text = software_lang.TSReadLangs("Yamira", "y_not_usb_storage_device");
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        private void Software_other_page_preloader()
        {
            // SOFTWARE ABOUT
            try
            {
                if (Application.OpenForms["yamira_about"] is YamiraAbout software_about)
                    software_about.About_Preloader();
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;
        private bool updaterLaunchInProgress;

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing && !volumeOperationInProgress;

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    updaterLaunchInProgress = true;
                    UpdaterLaunchResult launch;
                    try { launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName); }
                    finally { updaterLaunchInProgress = false; }
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }
            catch { }
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (Application.OpenForms[formName] == null)
                {
                    var tool = new T { Name = formName };
                    tool.Show();
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<YamiraAbout>("yamira_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void Yamira_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (volumeOperationInProgress)
            {
                e.Cancel = true;
                TS_MessageBoxEngine.TS_MessageBox(this, 2, new TSGetLangs(lang_path).TSReadLangs("Yamira", "y_usb_operations_busy"));
                return;
            }
            DisposeUSBIndicator();
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
        }
    }
}