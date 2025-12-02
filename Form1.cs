using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ÇokluDilÇeviriUygulaması.Models;
using ÇokluDilÇeviriUygulaması.Services;

namespace ÇokluDilÇeviriUygulaması
{
    public partial class Form1 : Form
    {
        private readonly TranslationService _translationService;
        private List<Language> _languages;
        private Dictionary<string, TabPage> _translationTabs;

        public Form1()
        {
            InitializeComponent();
            _translationService = new TranslationService();
            _languages = new List<Language>();
            _translationTabs = new Dictionary<string, TabPage>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadLanguages();
            UpdateStatus("Uygulama hazır. Çeviri yapabilirsiniz.");
        }

        private void LoadLanguages()
        {
            _languages = Language.GetSupportedLanguages();

            cmbSourceLanguage.DataSource = _languages.ToList();
            cmbSourceLanguage.DisplayMember = "ToString";
            cmbSourceLanguage.ValueMember = "Code";
            
            var turkishLanguage = _languages.FirstOrDefault(l => l.Code == "tr");
            if (turkishLanguage != null)
            {
                cmbSourceLanguage.SelectedItem = turkishLanguage;
            }

            clbTargetLanguages.Items.Clear();
            foreach (var language in _languages)
            {
                clbTargetLanguages.Items.Add(language, false);
            }

            var englishIndex = _languages.FindIndex(l => l.Code == "en");
            if (englishIndex >= 0)
            {
                clbTargetLanguages.SetItemChecked(englishIndex, true);
            }
        }

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            var sourceText = txtSourceText.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(sourceText))
            {
                MessageBox.Show("Lütfen çevrilecek metni giriniz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedTargetLanguages = clbTargetLanguages.CheckedIndices
                .Cast<int>()
                .Select(i => _languages[i])
                .ToList();

            if (selectedTargetLanguages.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir hedef dil seçiniz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sourceLanguage = (Language)cmbSourceLanguage.SelectedItem;
            if (sourceLanguage == null)
            {
                MessageBox.Show("Lütfen kaynak dili seçiniz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await TranslateAsync(sourceText, sourceLanguage.Code, selectedTargetLanguages);
        }

        private async Task TranslateAsync(string text, string sourceLanguageCode, List<Language> targetLanguages)
        {
            btnTranslate.Enabled = false;
            btnClear.Enabled = false;
            progressBar.Visible = true;
            UpdateStatus("Çeviri yapılıyor... Lütfen bekleyiniz.");

            try
            {
                var targetLanguageCodes = targetLanguages.Select(l => l.Code).ToList();
                
                var results = await _translationService.TranslateToMultipleLanguagesAsync(
                    text, 
                    sourceLanguageCode, 
                    targetLanguageCodes
                );

                tabControl.TabPages.Clear();
                _translationTabs.Clear();

                foreach (var targetLang in targetLanguages)
                {
                    var langCode = targetLang.Code;
                    if (results.ContainsKey(langCode))
                    {
                        var result = results[langCode];
                        CreateOrUpdateTranslationTab(targetLang, result);
                    }
                }

                UpdateStatus($"Çeviri tamamlandı! {results.Count(r => r.Value.IsSuccess)} dil başarıyla çevrildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Çeviri sırasında bir hata oluştu:\n{ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Çeviri sırasında hata oluştu.");
            }
            finally
            {
                btnTranslate.Enabled = true;
                btnClear.Enabled = true;
                progressBar.Visible = false;
            }
        }

        private void CreateOrUpdateTranslationTab(Language language, TranslationResult result)
        {
            TabPage tabPage;

            if (_translationTabs.ContainsKey(language.Code))
            {
                tabPage = _translationTabs[language.Code];
            }
            else
            {
                tabPage = new TabPage(language.NativeName);
                tabPage.UseVisualStyleBackColor = true;
                
                var textBox = new TextBox
                {
                    Multiline = true,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 10F),
                    ScrollBars = ScrollBars.Vertical,
                    ReadOnly = true,
                    BackColor = Color.White
                };
                
                tabPage.Controls.Add(textBox);
                _translationTabs[language.Code] = tabPage;
            }

            var textBoxControl = tabPage.Controls[0] as TextBox;
            if (textBoxControl != null)
            {
                if (result.IsSuccess)
                {
                    textBoxControl.Text = result.TranslatedText;
                    textBoxControl.ForeColor = Color.Black;
                    tabPage.Text = $"{language.NativeName} ✓";
                }
                else
                {
                    textBoxControl.Text = $"Hata: {result.ErrorMessage}";
                    textBoxControl.ForeColor = Color.Red;
                    tabPage.Text = $"{language.NativeName} ✗";
                }
            }

            if (!tabControl.TabPages.Contains(tabPage))
            {
                tabControl.TabPages.Add(tabPage);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSourceText.Clear();
            tabControl.TabPages.Clear();
            _translationTabs.Clear();
            UpdateStatus("Temizlendi. Yeni çeviri yapabilirsiniz.");
        }

        private void UpdateStatus(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateStatus), message);
                return;
            }

            toolStripStatusLabel.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _translationService?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
