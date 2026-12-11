using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace VarCoreStudio
{
    public partial class VarCoreStudio : Form
    {
        public VarCoreStudio()
        {
            InitializeComponent();

            string language = ConfigurationManager.AppSettings["language"];

            switch (language)
            {
                case "en":
                    languageComboBox.SelectedIndex = 0;
                    break;

                case "fr-CA":
                    languageComboBox.SelectedIndex = 1;
                    break;

                case "es":
                    languageComboBox.SelectedIndex = 2;
                    break;
            }

            ResizeControls();
        }
        private void ClearPanels()
        {
            homePanel.Visible = false;
            spriteCanvasPanel.Visible = false;
            assetPanel.Visible = false;
            audioPanel.Visible = false;
            converterPanel.Visible = false;
            docPanel.Visible = false;
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            homePanel.Visible = true;
        }

        private void spritesButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            spriteCanvasPanel.Visible = true;
        }

        private void assetButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            assetPanel.Visible = true;
        }

        private void audioButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            audioPanel.Visible = true;
        }

        private void converterButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            converterPanel.Visible = true;
        }

        private void docButton_Click(object sender, EventArgs e)
        {
            ClearPanels();
            docPanel.Visible = true;
        }

        private void VarCoreStudio_Load(object sender, EventArgs e)
        {
            ClearPanels();
            homePanel.Visible = true;
        }

        private void VarCoreStudio_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
        }

        private void ResizeControls()
        {
            // Tab Panel Auto Resize
            int tabPanelSize = (this.ClientSize.Width / 100) * 15;
            tabPanel.Size = new Size(tabPanelSize + 10, this.ClientSize.Height);
            tabPanel.Location = new Point(0, 0);

            // Tab Buttons Auto Resize
            int buttonHeight = this.ClientSize.Height / 20;
            int buttonGap = (this.ClientSize.Height / 1000) + buttonHeight;

            homeButton.Size = new Size(tabPanelSize, buttonHeight);
            homeButton.Location = new Point(0, 0);

            spritesButton.Size = new Size(tabPanelSize, buttonHeight);
            spritesButton.Location = new Point(0, homeButton.Location.Y + buttonGap);

            assetButton.Size = new Size(tabPanelSize, buttonHeight);
            assetButton.Location = new Point(0, spritesButton.Location.Y + buttonGap);

            audioButton.Size = new Size(tabPanelSize, buttonHeight);
            audioButton.Location = new Point(0, assetButton.Location.Y + buttonGap);

            converterButton.Size = new Size(tabPanelSize, buttonHeight);
            converterButton.Location = new Point(0, audioButton.Location.Y + buttonGap);

            docButton.Size = new Size(tabPanelSize, buttonHeight);
            docButton.Location = new Point(0, converterButton.Location.Y + buttonGap);

            languageLabel.Size = new Size(tabPanelSize - 5, buttonHeight);
            languageLabel.Location = new Point(0, docButton.Location.Y + buttonGap*13);

            languageComboBox.Width = tabPanelSize - 5;
            languageComboBox.Location = new Point(0, languageLabel.Location.Y + buttonGap);

            // Main Panel Auto Resize
            int mainPanelSize = (this.ClientSize.Width / 10) * 9;

            mainPanel.Size = new Size(mainPanelSize, this.ClientSize.Height);
            mainPanel.Location = new Point(tabPanelSize + 10, 0);

            // Assembly Panel Auto Resize
            int w = mainPanel.ClientSize.Width;
            int h = mainPanel.ClientSize.Height;

            Panel[] panels =
            {
                homePanel,
                spriteCanvasPanel,
                assetPanel,
                audioPanel,
                converterPanel,
                docPanel
            };

            foreach (Panel panel in panels)
            {
                panel.Location = new Point(0, 0);
                panel.Size = new Size(w, h);
            }

            // User Controls Auto Resize
            homeUserControl.Size = mainPanel.ClientSize;
            spriteCanvasUserControl.Size = mainPanel.ClientSize;
            assetLibUserControl.Size = mainPanel.ClientSize;
            docUserControl1.Size = mainPanel.ClientSize;
        }

        private void languageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string currentLanguage = ConfigurationManager.AppSettings["language"];
            var changeLanguage = new ChangeLanguage();

            switch (languageComboBox.SelectedIndex)
            {
                case 0:
                    if (currentLanguage != "en")
                    {
                        changeLanguage.UpdateConfig("language", "en");
                        Application.Restart();
                    }
                    break;

                case 1:
                    if (currentLanguage != "fr-CA")
                    {
                        changeLanguage.UpdateConfig("language", "fr-CA");
                        Application.Restart();
                    }
                    break;

                case 2:
                    if (currentLanguage != "es")
                    {
                        changeLanguage.UpdateConfig("language", "es");
                        Application.Restart();
                    }
                    break;
            }
        }
    }
}
