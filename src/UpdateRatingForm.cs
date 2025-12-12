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
    public partial class UpdateRatingForm : Form
    {
        public UpdateRatingForm()
        {
            InitializeComponent();
        }
        private int ratingId;

        public UpdateRatingForm(int id, int movieId, int userId, int score)
        {
            InitializeComponent();

            ratingId = id;

            txtRatingId.Text = id.ToString();
            txtMovieId.Text = movieId.ToString();
            txtUserId.Text = userId.ToString();
            txtScore.Text = score.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int newMovieId = int.Parse(txtMovieId.Text.Trim());
                int newUserId = int.Parse(txtUserId.Text.Trim());
                int newScore = int.Parse(txtScore.Text.Trim());

                if (newScore < 0 || newScore > 10)
                {
                    MessageBox.Show("Puan 0-10 arasında olmalıdır.");
                    return;
                }

                string query = @"
            UPDATE ratings
            SET movie_id = @m,
                user_id = @u,
                score = @s
            WHERE rating_id = @id";

                var p1 = new Npgsql.NpgsqlParameter("@m", newMovieId);
                var p2 = new Npgsql.NpgsqlParameter("@u", newUserId);
                var p3 = new Npgsql.NpgsqlParameter("@s", newScore);
                var p4 = new Npgsql.NpgsqlParameter("@id", ratingId);

                Database.ExecuteNonQuery(query, p1, p2, p3, p4);

                MessageBox.Show("Rating başarıyla güncellendi!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
