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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnListMovies_Click(object sender, EventArgs e)
        {

            {
                LoadMovies();
            }
        }
        private void LoadActors()
        {
            string query = "SELECT actor_id, imdb_id FROM actors ORDER BY actor_id";
            dgvActors.DataSource = Database.GetDataTable(query);

            dgvActors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActors.MultiSelect = false;
        }
        private void btnAddMovie_Click(object sender, EventArgs e)
        {
          
            AddMovieForm f = new AddMovieForm();
            f.ShowDialog();
        }

        private void btnAddActor_Click(object sender, EventArgs e)
        {
          
            AddActorForm f = new AddActorForm();
            f.ShowDialog();
        }

        private void btnAddRating_Click(object sender, EventArgs e)
        {
            {
                AddRatingForm f = new AddRatingForm();
                f.ShowDialog();
            }
        }
        private void LoadMovies()
        {
            string query = "SELECT movie_id, title, release_year, duration, budget FROM movies ORDER BY movie_id";
            dgvMovies.DataSource = Database.GetDataTable(query);

            // Seçim modu ve görsel ayarlar (isteğe bağlı ama faydalı)
            dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovies.MultiSelect = false;
        }
        private void btnDeleteMovie_Click(object sender, EventArgs e)
        {
            // seçim yoksa CurrentRow kontrolü
            DataGridViewRow selectedRow = null;
            if (dgvMovies.SelectedRows.Count > 0)
                selectedRow = dgvMovies.SelectedRows[0];
            else if (dgvMovies.CurrentRow != null)
                selectedRow = dgvMovies.CurrentRow;

            if (selectedRow == null)
            {
                MessageBox.Show("Lütfen silinecek filmi listeden seçiniz.");
                return;
            }

            // movie_id sütununu güvenle al
            if (selectedRow.Cells["movie_id"].Value == null)
            {
                MessageBox.Show("Seçili satırda movie_id bulunamadı.");
                return;
            }

            int movieId = Convert.ToInt32(selectedRow.Cells["movie_id"].Value);

            var confirm = MessageBox.Show(
                "Bu filmi silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            try
            {
                string sql = "DELETE FROM movies WHERE movie_id = @id";
                var param = new Npgsql.NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = movieId };

                int affected = Database.ExecuteNonQuery(sql, param);

                if (affected > 0)
                    MessageBox.Show("Film başarıyla silindi.");
                else
                    MessageBox.Show("Film silinemedi (kayıt bulunamadı).");

                LoadMovies();   // listeyi yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        
        }

        private void btnDeleteActor_Click(object sender, EventArgs e)
        {
            if (dgvActors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek oyuncuyu seçiniz.");
                return;
            }

            int actorId = Convert.ToInt32(dgvActors.SelectedRows[0].Cells["actor_id"].Value);

            var confirm = MessageBox.Show(
                "Bu oyuncuyu silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            try
            {
                string sql = "DELETE FROM actors WHERE actor_id = @id";
                var param = new Npgsql.NpgsqlParameter("@id", actorId);

                Database.ExecuteNonQuery(sql, param);

                MessageBox.Show("Oyuncu başarıyla silindi.");
                LoadActors();  // liste güncelle
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        

        private void btnListActors_Click(object sender, EventArgs e)
        {
            {
                LoadActors();
            }
        }
        private void LoadRatings()
        {
            string query = "SELECT rating_id, movie_id, user_id, score FROM ratings ORDER BY rating_id";
            dgvRatings.DataSource = Database.GetDataTable(query);

            dgvRatings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRatings.MultiSelect = false;
        }

        private void btnListRatings_Click(object sender, EventArgs e)
        {
            LoadRatings();
        }

        private void btnDeleteRating_Click(object sender, EventArgs e)
        {
            if (dgvRatings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ratingi seçiniz.");
                return;
            }

            int ratingId = Convert.ToInt32(dgvRatings.SelectedRows[0].Cells["rating_id"].Value);

            var confirm = MessageBox.Show(
                "Bu ratingi silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            try
            {
                string sql = "DELETE FROM ratings WHERE rating_id = @id";
                var param = new Npgsql.NpgsqlParameter("@id", ratingId);

                Database.ExecuteNonQuery(sql, param);

                MessageBox.Show("Rating silindi.");
                LoadRatings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSearchMovie_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchMovie.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Aramak için bir kelime girin.");
                return;
            }

            string query = @"
        SELECT movie_id, title, release_year, duration, budget
        FROM movies
        WHERE LOWER(title) LIKE LOWER(@key)
        ORDER BY movie_id";

            var param = new Npgsql.NpgsqlParameter("@key", "%" + keyword + "%");

            dgvMovies.DataSource = Database.GetDataTable(query, param);
        }

        private void btnUpdateMovie_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek filmi seçin.");
                return;
            }

            var row = dgvMovies.SelectedRows[0];

            int id = Convert.ToInt32(row.Cells["movie_id"].Value);
            string title = row.Cells["title"].Value.ToString();
            int year = Convert.ToInt32(row.Cells["release_year"].Value);
            int duration = Convert.ToInt32(row.Cells["duration"].Value);
            decimal budget = Convert.ToDecimal(row.Cells["budget"].Value);

            UpdateMovieForm f = new UpdateMovieForm(id, title, year, duration, budget);
            f.ShowDialog();

            // Güncelleme sonrası tabloyu yenile
            LoadMovies();
        }

        private void btnUpdateActor_Click(object sender, EventArgs e)
        {
            if (dgvActors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek oyuncuyu seçin.");
                return;
            }

            var row = dgvActors.SelectedRows[0];

            int id = Convert.ToInt32(row.Cells["actor_id"].Value);
            string imdb = row.Cells["imdb_id"].Value.ToString();

            UpdateActorForm f = new UpdateActorForm(id, imdb);
            f.ShowDialog();

            LoadActors();  // güncelleme sonrası liste yenile
        }

        private void btnUpdateRating_Click(object sender, EventArgs e)
        {
            if (dgvRatings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek ratingi seçiniz.");
                return;
            }

            var row = dgvRatings.SelectedRows[0];

            int id = Convert.ToInt32(row.Cells["rating_id"].Value);
            int movieId = Convert.ToInt32(row.Cells["movie_id"].Value);
            int userId = Convert.ToInt32(row.Cells["user_id"].Value);
            int score = Convert.ToInt32(row.Cells["score"].Value);

            UpdateRatingForm f = new UpdateRatingForm(id, movieId, userId, score);
            f.ShowDialog();

            LoadRatings(); // tabloyu yenile
        }
    }
}


    