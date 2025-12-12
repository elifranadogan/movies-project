using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieApp
{
    public partial class UpdateMovieForm : Form
    {
        public UpdateMovieForm()
        {
            InitializeComponent();
        }
        private int movieId;

        public UpdateMovieForm(int id, string title, int year, int duration, decimal budget)
        {
            InitializeComponent();

            movieId = id;
            txtMovieId.Text = id.ToString();
            txtTitle.Text = title;
            txtYear.Text = year.ToString();
            txtDuration.Text = duration.ToString();
            txtBudget.Text = budget.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string newTitle = txtTitle.Text.Trim();
                int newYear = int.Parse(txtYear.Text.Trim());
                int newDuration = int.Parse(txtDuration.Text.Trim());
                decimal newBudget = decimal.Parse(txtBudget.Text.Trim());

                string query = @"
            UPDATE movies
            SET title = @t,
                release_year = @y,
                duration = @d,
                budget = @b
            WHERE movie_id = @id";

                var p1 = new Npgsql.NpgsqlParameter("@t", newTitle);
                var p2 = new Npgsql.NpgsqlParameter("@y", newYear);
                var p3 = new Npgsql.NpgsqlParameter("@d", newDuration);
                var p4 = new Npgsql.NpgsqlParameter("@b", newBudget);
                var p5 = new Npgsql.NpgsqlParameter("@id", movieId);

                Database.ExecuteNonQuery(query, p1, p2, p3, p4, p5);

                MessageBox.Show("Film başarıyla güncellendi!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
