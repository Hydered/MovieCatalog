using System;
using System.Windows.Forms;
using MovieCatalog.Models;

namespace MovieCatalog
{
    public partial class MovieForm : Form
    {
        public Movie Movie { get; private set; }

        public MovieForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название фильма");
                return;
            }

            Movie = new Movie
            {
                Id = new Random().Next(100000),
                Title = txtTitle.Text,
                Genre = cmbGenre.Text,
                Director = txtDirector.Text,
                Year = (int)numYear.Value,
                Rating = (int)numRating.Value,
                Favorite = chkFavorite.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
