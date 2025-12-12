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
    public partial class AddActorForm : Form
    {
        public AddActorForm()
        {
            InitializeComponent();
        }

        private void btnAddActor_Click(object sender, EventArgs e)
        {
           
            try
            {
                string name = txtActorName.Text;
                DateTime birthDate = DateTime.Parse(txtBirthDate.Text);

                var p1 = new Npgsql.NpgsqlParameter("p_name", name);
                var p2 = new Npgsql.NpgsqlParameter("p_birth", birthDate);

                Database.ExecuteProcedure("sp_add_actor", p1, p2);

                MessageBox.Show("Oyuncu başarıyla eklendi!", "Başarılı");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    
    }
}
