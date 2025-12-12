using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace MovieApp
{
    public partial class AddMovieForm : Form
    {
        public AddMovieForm()
        {
            InitializeComponent();
        }
        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            MessageBox.Show("BUTON TIKLANDI");  // TEST

            try
            {

                string title = txtTitle.Text;
                int year = int.Parse(txtYear.Text);
                int duration = int.Parse(txtDuration.Text);
                int studioId = int.Parse(txtStudioId.Text);
                decimal budget = decimal.Parse(txtBudget.Text);

                var p1 = new NpgsqlParameter("p_title", title);
                var p2 = new NpgsqlParameter("p_release_year", year);
                var p3 = new NpgsqlParameter("p_duration", duration);
                var p4 = new NpgsqlParameter("p_studio_id", studioId);
                var p5 = new NpgsqlParameter("p_budget", budget);

                Database.ExecuteProcedure("sp_add_movie", p1, p2, p3, p4, p5);

                MessageBox.Show("Film başarıyla eklendi!", "Başarılı");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
           
        }
    }

}
