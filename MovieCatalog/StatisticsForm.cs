using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MovieCatalog.Models;

namespace MovieCatalog
{
    public class StatisticsForm : Form
    {
        public StatisticsForm(List<Movie> movies)
        {
            this.Text = "Статистика";
            this.Width = 400;
            this.Height = 300;

            double avg = movies.Count > 0 ? movies.Average(m => m.Rating) : 0;

            Label lbl = new Label
            {
                Text = $"Всего фильмов: {movies.Count}\nСредний рейтинг: {avg:F2}",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            this.Controls.Add(lbl);
        }
    }
}
