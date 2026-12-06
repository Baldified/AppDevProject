using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class ColorPalette : UserControl
    {
        public event EventHandler<Color> ColorSelected;
        public Color SelectedColor { get; private set; } = Color.Black;

        public ColorPalette()
        {
            InitializeComponent();
            tlpColorGrid.Dock = DockStyle.Fill;
            BuildAutoGrid(rows: 6, cols: 10);
        }

        private void BuildAutoGrid(int rows, int cols)
        {

            tlpColorGrid.Controls.Clear();
            tlpColorGrid.ColumnStyles.Clear();
            tlpColorGrid.RowStyles.Clear();

            tlpColorGrid.RowCount = rows;
            tlpColorGrid.ColumnCount = cols;


            for (int c = 0; c < cols; c++)
                tlpColorGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));

            for (int r = 0; r < rows; r++)
                tlpColorGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Color cellColor = GetPaletteColor(r, c, rows, cols);

                    Button btn = new Button
                    {
                        Dock = DockStyle.Fill,
                        BackColor = cellColor,
                        FlatStyle = FlatStyle.Flat,
                        Margin = new Padding(1),
                        Cursor = Cursors.Hand,
                        Tag = cellColor
                    };

                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);

                    btn.Click += (sender, e) =>
                    {
                        if (sender is Button clicked && clicked.Tag is Color chosen)
                        {
                            SelectedColor = chosen;
                            ColorSelected?.Invoke(this, chosen);
                        }
                    };

                    tlpColorGrid.Controls.Add(btn, c, r);
                }
            }
        }

        private Color GetPaletteColor(int row, int col, int totalRows, int totalCols)
        {
            if (row == 0)
            {
                int gray = (int)(255.0 * col / (totalCols - 1));
                return Color.FromArgb(gray, gray, gray);
            }
            double hue = (360.0 * col) / totalCols;
            double lightness = 0.85 - (0.65 * (row - 1) / Math.Max(1, totalRows - 2));
            return ColorFromHsl(hue, 0.85, lightness);
        }

        private Color ColorFromHsl(double hue, double saturation, double lightness)
        {
            double chroma = (1 - Math.Abs(2 * lightness - 1)) * saturation;
            double secondaryColor = chroma * (1 - Math.Abs((hue / 60.0) % 2 - 1));
            double lightnessMatch = lightness - chroma / 2.0;
            double red = 0;
            double green = 0;
            double blue = 0;

            if (hue < 60)
            {
                red = chroma;
                green = secondaryColor;
            }
            else if (hue < 120)
            {
                red = secondaryColor;
                green = chroma;
            }
            else if (hue < 180)
            {
                green = chroma;
                blue = secondaryColor;
            }
            else if (hue < 240)
            {
                green = secondaryColor;
                blue = chroma;
            }
            else if (hue < 300)
            {
                red = secondaryColor;
                blue = chroma;
            }
            else
            {
                red = chroma;
                blue = secondaryColor;
            }
            int finalRed = (int)Math.Round((red + lightnessMatch) * 255);
            int finalGreen = (int)Math.Round((green + lightnessMatch) * 255);
            int finalBlue = (int)Math.Round((blue + lightnessMatch) * 255);

            return Color.FromArgb(finalRed, finalGreen, finalBlue);
        }

    }
}
