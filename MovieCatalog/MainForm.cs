using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MovieCatalog.Models;
using MovieCatalog.Services;

namespace MovieCatalog
{
    public partial class MainForm : Form
    {
        private List<Movie> movies = new List<Movie>();

        public MainForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            movies = JsonService.Load();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = movies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                filtered = filtered.Where(m => m.Title.ToLower().Contains(txtSearch.Text.ToLower()));

            if (cmbGenre.SelectedIndex > 0)
                filtered = filtered.Where(m => m.Genre == cmbGenre.SelectedItem.ToString());

            if (chkFavorites.Checked)
                filtered = filtered.Where(m => m.Favorite);

            dataGridMovies.DataSource = filtered.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new MovieForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                movies.Add(form.Movie);
                JsonService.Save(movies);
                ApplyFilters();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridMovies.CurrentRow == null) return;

            Movie selected = (Movie)dataGridMovies.CurrentRow.DataBoundItem;
            movies.Remove(selected);
            JsonService.Save(movies);
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void cmbGenre_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
        private void chkFavorites_CheckedChanged(object sender, EventArgs e) => ApplyFilters();

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            var stats = new StatisticsForm(movies);
            stats.ShowDialog();
        }
    }
}
