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
    public partial class AddRatingForm : Form
    {
        public AddRatingForm()
        {
            InitializeComponent();
        }

        private void btnAddRating_Click(object sender, EventArgs e)
        {
            try
            {
                int movieId = int.Parse(txtMovieId.Text.Trim());
                int userId = int.Parse(txtUserId.Text.Trim());
                int score = int.Parse(txtScore.Text.Trim());

                if (score < 0 || score > 10)
                {
                    MessageBox.Show("Puan 0 ile 10 arasında olmalıdır.", "Uyarı");
                    return;
                }

                var p1 = new Npgsql.NpgsqlParameter("p_movie_id", movieId);
                var p2 = new Npgsql.NpgsqlParameter("p_user_id", userId);
                var p3 = new Npgsql.NpgsqlParameter("p_score", score);

                Database.ExecuteProcedure("sp_add_rating", p1, p2, p3);

                MessageBox.Show("Puan başarıyla eklendi!", "Başarılı");
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen tüm alanlara geçerli sayı giriniz.", "Hata");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }
    }
}
