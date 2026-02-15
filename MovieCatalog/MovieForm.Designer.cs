using System.Windows.Forms;

namespace MovieCatalog
{
    partial class MovieForm
    {
        private TextBox txtTitle;
        private TextBox txtDirector;
        private ComboBox cmbGenre;
        private NumericUpDown numYear;
        private NumericUpDown numRating;
        private CheckBox chkFavorite;
        private Button btnSave;

        private void InitializeComponent()
        {
            this.Text = "Фильм";
            this.Width = 400;
            this.Height = 350;

            Label lblTitle = new Label { Text = "Название", Top = 20, Left = 20 };
            txtTitle = new TextBox { Top = 40, Left = 20, Width = 300 };

            Label lblDirector = new Label { Text = "Режиссёр", Top = 70, Left = 20 };
            txtDirector = new TextBox { Top = 90, Left = 20, Width = 300 };

            Label lblGenre = new Label { Text = "Жанр", Top = 120, Left = 20 };
            cmbGenre = new ComboBox { Top = 140, Left = 20, Width = 200 };
            cmbGenre.Items.AddRange(new object[] { "Драма", "Комедия", "Фантастика", "Боевик" });

            Label lblYear = new Label { Text = "Год", Top = 170, Left = 20 };
            numYear = new NumericUpDown { Top = 190, Left = 20, Minimum = 1900, Maximum = 2100 };

            Label lblRating = new Label { Text = "Рейтинг (1-10)", Top = 220, Left = 20 };
            numRating = new NumericUpDown { Top = 240, Left = 20, Minimum = 1, Maximum = 10 };

            chkFavorite = new CheckBox { Text = "В избранное", Top = 270, Left = 20 };

            btnSave = new Button { Text = "Сохранить", Top = 270, Left = 150 };
            btnSave.Click += btnSave_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblDirector);
            this.Controls.Add(txtDirector);
            this.Controls.Add(lblGenre);
            this.Controls.Add(cmbGenre);
            this.Controls.Add(lblYear);
            this.Controls.Add(numYear);
            this.Controls.Add(lblRating);
            this.Controls.Add(numRating);
            this.Controls.Add(chkFavorite);
            this.Controls.Add(btnSave);
        }
    }
}
