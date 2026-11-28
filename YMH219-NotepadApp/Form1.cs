using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NoteStorageService _storageService;
        private List<Not> _allNotes = new List<Not>();
        private Not? _selectedNote;

        private Panel topbar = null!;
        private Label lblStatus = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbFilterCategory = null!;
        private ListBox lstNotes = null!;
        private TextBox txtTitle = null!;
        private ComboBox cmbCategory = null!;
        private RichTextBox rtbContent = null!;
        private Label lblDates = null!;
        private Button btnNew = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Button btnExportTxt = null!;
        private Button btnBold = null!;
        private Button btnItalic = null!;
        private Button btnUnderline = null!;
        private ComboBox cmbFontSize = null!;

        public Form1()
        {
            InitializeComponent();
            _storageService = new NoteStorageService();
            BuildInterface();
            BindEvents();
            LoadInitialData();
        }

        private void BuildInterface()
        {
            Text = "NEXUS NOTES STUDIO - JSON & File I/O Not Defteri";
            Size = new Size(1160, 740);
            MinimumSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            topbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label title = new Label
            {
                Text = "NEXUS NOTES STUDIO (JSON Serialization & File I/O)",
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 20),
                AutoSize = true
            };

            lblStatus = new Label
            {
                Text = "DURUM: Hazir",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                Dock = DockStyle.Right,
                Width = 480,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 24, 0)
            };

            topbar.Controls.Add(title);
            topbar.Controls.Add(lblStatus);

            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 390,
                BackColor = Color.FromArgb(22, 31, 48),
                Padding = new Padding(16)
            };

            Label lblSearchHeader = new Label
            {
                Text = "Kayitli Notlar (Ara / Filtrele)",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(16, 14),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(16, 44),
                Size = new Size(225, 30),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Baslik veya icerik ara..."
            };

            cmbFilterCategory = new ComboBox
            {
                Location = new Point(250, 44),
                Size = new Size(124, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White
            };
            cmbFilterCategory.Items.AddRange(new object[] { "Tumu", "Genel", "Ders", "Proje", "Kisisel", "Is" });
            cmbFilterCategory.SelectedIndex = 0;

            lstNotes = new ListBox
            {
                Location = new Point(16, 86),
                Size = new Size(358, 530),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(226, 232, 240),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                ItemHeight = 28
            };

            leftPanel.Controls.AddRange(new Control[] { lblSearchHeader, txtSearch, cmbFilterCategory, lstNotes });

            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22)
            };

            Panel editorTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95
            };

            Panel categoryContainer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 190,
                Padding = new Padding(12, 0, 0, 0)
            };

            Label lblCatCaption = new Label
            {
                Text = "Kategori",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(12, 0),
                AutoSize = true
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(12, 26),
                Width = 175,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f)
            };
            cmbCategory.Items.AddRange(new object[] { "Genel", "Ders", "Proje", "Kisisel", "Is" });
            cmbCategory.SelectedIndex = 0;

            categoryContainer.Controls.Add(lblCatCaption);
            categoryContainer.Controls.Add(cmbCategory);

            Panel titleContainer = new Panel
            {
                Dock = DockStyle.Fill
            };

            Label lblTitleCaption = new Label
            {
                Text = "Not Basligi",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(0, 0),
                AutoSize = true
            };

            txtTitle = new TextBox
            {
                Location = new Point(0, 26),
                Width = titleContainer.Width,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                PlaceholderText = "Not basligini girin..."
            };

            lblDates = new Label
            {
                Text = "Yeni Not Modu - Henuz kaydedilmedi",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(0, 66),
                AutoSize = true
            };

            titleContainer.Controls.Add(lblTitleCaption);
            titleContainer.Controls.Add(txtTitle);
            titleContainer.Controls.Add(lblDates);

            editorTopBar.Controls.Add(titleContainer);
            editorTopBar.Controls.Add(categoryContainer);

            // Zengin Metin Bicimlendirme Arac Cubugu
            FlowLayoutPanel formatBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(22, 31, 48),
                Padding = new Padding(6, 5, 6, 5),
                FlowDirection = FlowDirection.LeftToRight
            };

            btnBold = CreateFormatButton("B", FontStyle.Bold);
            btnItalic = CreateFormatButton("I", FontStyle.Italic);
            btnUnderline = CreateFormatButton("U", FontStyle.Underline);

            Label lblSize = new Label
            {
                Text = "Boyut:",
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Margin = new Padding(12, 6, 4, 0),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            cmbFontSize = new ComboBox
            {
                Width = 65,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f),
                Margin = new Padding(0, 2, 0, 0)
            };
            cmbFontSize.Items.AddRange(new object[] { "10", "11", "12", "14", "16", "18", "22" });
            cmbFontSize.SelectedItem = "11";

            formatBar.Controls.AddRange(new Control[] { btnBold, btnItalic, btnUnderline, lblSize, cmbFontSize });

            FlowLayoutPanel bottomButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(0, 12, 0, 0),
                FlowDirection = FlowDirection.LeftToRight
            };

            btnNew = CreateButton("+ Yeni Not", Point.Empty, new Size(135, 44), Color.FromArgb(71, 85, 105));
            btnSave = CreateButton("Kaydet / Guncelle", Point.Empty, new Size(175, 44), Color.FromArgb(16, 185, 129));
            btnDelete = CreateButton("Notu Sil", Point.Empty, new Size(135, 44), Color.FromArgb(239, 68, 68));
            btnExportTxt = CreateButton(".TXT Disa Aktar", Point.Empty, new Size(165, 44), Color.FromArgb(99, 102, 241));

            btnNew.Margin = new Padding(0, 0, 10, 0);
            btnSave.Margin = new Padding(0, 0, 10, 0);
            btnDelete.Margin = new Padding(0, 0, 10, 0);
            btnExportTxt.Margin = new Padding(0);

            bottomButtons.Controls.AddRange(new Control[] { btnNew, btnSave, btnDelete, btnExportTxt });

            rtbContent = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };

            rightPanel.Controls.Add(rtbContent);
            rightPanel.Controls.Add(formatBar);
            rightPanel.Controls.Add(bottomButtons);
            rightPanel.Controls.Add(editorTopBar);

            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Controls.Add(topbar);
        }

        private Button CreateFormatButton(string text, FontStyle style)
        {
            return new Button
            {
                Text = text,
                Size = new Size(34, 30),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, style),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };
        }

        private Button CreateButton(string text, Point location, Size size, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void BindEvents()
        {
            btnNew.Click += (s, e) => ResetEditor();
            btnSave.Click += (s, e) => SaveOrUpdateNote();
            btnDelete.Click += (s, e) => DeleteSelectedNote();
            btnExportTxt.Click += (s, e) => ExportSelectedNote();
            lstNotes.SelectedIndexChanged += (s, e) => OnNoteSelected();
            txtSearch.TextChanged += (s, e) => RefreshNoteList();
            cmbFilterCategory.SelectedIndexChanged += (s, e) => RefreshNoteList();

            btnBold.Click += (s, e) => ToggleFontStyle(FontStyle.Bold);
            btnItalic.Click += (s, e) => ToggleFontStyle(FontStyle.Italic);
            btnUnderline.Click += (s, e) => ToggleFontStyle(FontStyle.Underline);
            cmbFontSize.SelectedIndexChanged += (s, e) => ChangeSelectionFontSize();
        }

        private void ToggleFontStyle(FontStyle style)
        {
            Font current = rtbContent.SelectionFont ?? rtbContent.Font;
            FontStyle newStyle = current.Style.HasFlag(style)
                ? current.Style & ~style
                : current.Style | style;

            rtbContent.SelectionFont = new Font(current.FontFamily, current.Size, newStyle);
            rtbContent.Focus();
        }

        private void ChangeSelectionFontSize()
        {
            if (float.TryParse(cmbFontSize.SelectedItem?.ToString(), out float size))
            {
                Font current = rtbContent.SelectionFont ?? rtbContent.Font;
                rtbContent.SelectionFont = new Font(current.FontFamily, size, current.Style);
                rtbContent.Focus();
            }
        }

        private void LoadInitialData()
        {
            _allNotes = _storageService.LoadNotes(out string msg);
            UpdateStatus(msg, Color.FromArgb(56, 189, 248));
            RefreshNoteList();
        }

        private void RefreshNoteList()
        {
            string query = txtSearch.Text.Trim().ToLowerInvariant();
            string selectedCat = cmbFilterCategory.SelectedItem?.ToString() ?? "Tumu";

            var filtered = _allNotes
                .Where(n => selectedCat == "Tumu" || n.Kategori == selectedCat)
                .Where(n => string.IsNullOrEmpty(query) ||
                            n.Baslik.ToLowerInvariant().Contains(query) ||
                            n.Icerik.ToLowerInvariant().Contains(query))
                .OrderByDescending(n => n.GuncellemeTarihi)
                .ToList();

            lstNotes.DataSource = null;
            lstNotes.DataSource = filtered;
        }

        private void OnNoteSelected()
        {
            Not? note = lstNotes.SelectedItem as Not;
            if (note == null) return;

            _selectedNote = note;
            txtTitle.Text = note.Baslik;
            cmbCategory.SelectedItem = note.Kategori;

            if (!string.IsNullOrWhiteSpace(note.ZenginIcerikRtf))
            {
                try
                {
                    rtbContent.Rtf = note.ZenginIcerikRtf;
                }
                catch
                {
                    rtbContent.Text = note.Icerik;
                }
            }
            else
            {
                rtbContent.Text = note.Icerik;
            }

            lblDates.Text = $"Olusturma: {note.OlusturmaTarihi:dd.MM.yyyy HH:mm}   |   Son Guncelleme: {note.GuncellemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void SaveOrUpdateNote()
        {
            string title = txtTitle.Text.Trim();
            string content = rtbContent.Text.Trim();
            string rtfContent = rtbContent.Rtf ?? string.Empty;
            string category = cmbCategory.SelectedItem?.ToString() ?? "Genel";

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Lutfen not icin bir baslik girin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            try
            {
                if (_selectedNote == null)
                {
                    var newNote = new Not
                    {
                        Baslik = title,
                        Icerik = content,
                        ZenginIcerikRtf = rtfContent,
                        Kategori = category,
                        OlusturmaTarihi = DateTime.Now,
                        GuncellemeTarihi = DateTime.Now
                    };
                    _allNotes.Add(newNote);
                    _selectedNote = newNote;
                    UpdateStatus("Yeni not eklendi ve JSON dosyasina kaydedildi.", Color.FromArgb(52, 211, 153));
                }
                else
                {
                    _selectedNote.Baslik = title;
                    _selectedNote.Icerik = content;
                    _selectedNote.ZenginIcerikRtf = rtfContent;
                    _selectedNote.Kategori = category;
                    _selectedNote.GuncellemeTarihi = DateTime.Now;
                    UpdateStatus("Not guncellendi ve JSON dosyasina kaydedildi.", Color.FromArgb(52, 211, 153));
                }

                _storageService.SaveNotes(_allNotes);
                RefreshNoteList();
                lstNotes.SelectedItem = _selectedNote;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme sirasinda hata olustu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelectedNote()
        {
            if (_selectedNote == null)
            {
                MessageBox.Show("Silmek icin listeden bir not secin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"'{_selectedNote.Baslik}' baslikli not silinsin mi?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _allNotes.Remove(_selectedNote);
                _storageService.SaveNotes(_allNotes);
                ResetEditor();
                RefreshNoteList();
                UpdateStatus("Not silindi ve JSON veritabani guncellendi.", Color.FromArgb(251, 191, 36));
            }
        }

        private void ExportSelectedNote()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Disa aktarmak icin bir not secin veya baslik/icerik girin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Not noteToExport = _selectedNote ?? new Not
            {
                Baslik = txtTitle.Text.Trim(),
                Icerik = rtbContent.Text,
                Kategori = cmbCategory.SelectedItem?.ToString() ?? "Genel"
            };

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyasi (*.txt)|*.txt";
                sfd.FileName = $"{noteToExport.Baslik.Replace(" ", "_")}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _storageService.ExportNoteAsTxt(noteToExport, sfd.FileName);
                        UpdateStatus("Secili not .TXT olarak disa aktarildi.", Color.FromArgb(52, 211, 153));
                        MessageBox.Show("Not basariyla .txt dosyasi olarak kaydedildi.", "Basarili", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Disa aktarma hatasi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ResetEditor()
        {
            _selectedNote = null;
            lstNotes.ClearSelected();
            txtTitle.Clear();
            rtbContent.Clear();
            rtbContent.Font = new Font("Segoe UI", 11);
            cmbCategory.SelectedIndex = 0;
            cmbFontSize.SelectedItem = "11";
            lblDates.Text = "Yeni Not Modu - Henuz kaydedilmedi";
            txtTitle.Focus();
            UpdateStatus("Yeni not olusturma modu", Color.FromArgb(56, 189, 248));
        }

        private void UpdateStatus(string message, Color color)
        {
            lblStatus.Text = $"DURUM: {message}";
            lblStatus.ForeColor = color;
        }
    }
}
