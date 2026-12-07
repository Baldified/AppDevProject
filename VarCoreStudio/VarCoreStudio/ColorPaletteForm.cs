using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class ColorPaletteForm : Form
    {
        public Color SelectedColor
        {
            get
            {
                return preview.BackColor;
            }
        }

        public ColorPaletteForm()
        {
            InitializeComponent();

            colorPalette1.ColorSelected += ChangeColor;
        }

        public ColorPaletteForm(Color currentColor) : this()
        {
            preview.BackColor = currentColor;
        }

        private void ChangeColor(object sender, Color color)
        {
            preview.BackColor = color;
        }
    }
}