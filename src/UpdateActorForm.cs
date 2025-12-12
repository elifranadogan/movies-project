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
    public partial class UpdateActorForm : Form
    {
        public UpdateActorForm()
        {
            InitializeComponent();
        }
        private int actorId;

        public UpdateActorForm(int id, string imdb)
        {
            InitializeComponent();

            actorId = id;
            txtActorId.Text = id.ToString();
            txtImdb.Text = imdb;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string newImdb = txtImdb.Text.Trim();

                string query = @"
            UPDATE actors
            SET imdb_id = @imdb
            WHERE actor_id = @id";

                var p1 = new Npgsql.NpgsqlParameter("@imdb", newImdb);
                var p2 = new Npgsql.NpgsqlParameter("@id", actorId);

                Database.ExecuteNonQuery(query, p1, p2);

                MessageBox.Show("Oyuncu başarıyla güncellendi!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
