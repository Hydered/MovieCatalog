using System.Windows.Forms;

namespace MovieCatalog
{
    partial class MainForm
    {
        private DataGridView dataGridMovies;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnStatistics;
        private TextBox txtSearch;
        private ComboBox cmbGenre;
        private CheckBox chkFavorites;

        private void InitializeComponent()
        {
            this.Text = "Каталог фильмов";
            this.Width = 900;
            this.Height = 550;

            dataGridMovies = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 350,
                AutoGenerateColumns = true
            };

            txtSearch = new TextBox { Left = 20, Top = 370, Width = 200 };
            cmbGenre = new ComboBox { Left = 240, Top = 370, Width = 150 };
            cmbGenre.Items.AddRange(new object[] { "Все", "Драма", "Комедия", "Фантастика", "Боевик" });
            cmbGenre.SelectedIndex = 0;

            chkFavorites = new CheckBox { Left = 410, Top = 373, Text = "Только избранные" };

            btnAdd = new Button { Left = 20, Top = 420, Width = 120, Text = "Добавить" };
            btnDelete = new Button { Left = 160, Top = 420, Width = 120, Text = "Удалить" };
            btnStatistics = new Button { Left = 300, Top = 420, Width = 120, Text = "Статистика" };

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnStatistics.Click += btnStatistics_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbGenre.SelectedIndexChanged += cmbGenre_SelectedIndexChanged;
            chkFavorites.CheckedChanged += chkFavorites_CheckedChanged;

            this.Controls.Add(dataGridMovies);
            this.Controls.Add(txtSearch);
            this.Controls.Add(cmbGenre);
            this.Controls.Add(chkFavorites);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnStatistics);
        }
    }
}
