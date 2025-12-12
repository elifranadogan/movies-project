namespace MovieApp
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvMovies = new System.Windows.Forms.DataGridView();
            this.btnListMovies = new System.Windows.Forms.Button();
            this.btnAddMovie = new System.Windows.Forms.Button();
            this.btnAddActor = new System.Windows.Forms.Button();
            this.btnAddRating = new System.Windows.Forms.Button();
            this.btnDeleteMovie = new System.Windows.Forms.Button();
            this.btnDeleteActor = new System.Windows.Forms.Button();
            this.btnDeleteRating = new System.Windows.Forms.Button();
            this.dgvActors = new System.Windows.Forms.DataGridView();
            this.btnListActors = new System.Windows.Forms.Button();
            this.dgvRatings = new System.Windows.Forms.DataGridView();
            this.btnListRatings = new System.Windows.Forms.Button();
            this.btnSearchMovie = new System.Windows.Forms.Button();
            this.txtSearchMovie = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUpdateMovie = new System.Windows.Forms.Button();
            this.btnUpdateActor = new System.Windows.Forms.Button();
            this.btnUpdateRating = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatings)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMovies
            // 
            this.dgvMovies.AllowUserToAddRows = false;
            this.dgvMovies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovies.Location = new System.Drawing.Point(25, 215);
            this.dgvMovies.Name = "dgvMovies";
            this.dgvMovies.ReadOnly = true;
            this.dgvMovies.RowHeadersWidth = 51;
            this.dgvMovies.RowTemplate.Height = 24;
            this.dgvMovies.Size = new System.Drawing.Size(591, 179);
            this.dgvMovies.TabIndex = 0;
            // 
            // btnListMovies
            // 
            this.btnListMovies.Location = new System.Drawing.Point(639, 64);
            this.btnListMovies.Name = "btnListMovies";
            this.btnListMovies.Size = new System.Drawing.Size(149, 23);
            this.btnListMovies.TabIndex = 1;
            this.btnListMovies.Text = "Filmleri Listele";
            this.btnListMovies.UseVisualStyleBackColor = true;
            this.btnListMovies.Click += new System.EventHandler(this.btnListMovies_Click);
            // 
            // btnAddMovie
            // 
            this.btnAddMovie.Location = new System.Drawing.Point(639, 186);
            this.btnAddMovie.Name = "btnAddMovie";
            this.btnAddMovie.Size = new System.Drawing.Size(149, 23);
            this.btnAddMovie.TabIndex = 1;
            this.btnAddMovie.Text = "Film Ekle";
            this.btnAddMovie.UseVisualStyleBackColor = true;
            this.btnAddMovie.Click += new System.EventHandler(this.btnAddMovie_Click);
            // 
            // btnAddActor
            // 
            this.btnAddActor.Location = new System.Drawing.Point(639, 215);
            this.btnAddActor.Name = "btnAddActor";
            this.btnAddActor.Size = new System.Drawing.Size(149, 23);
            this.btnAddActor.TabIndex = 1;
            this.btnAddActor.Text = "Oyuncu Ekle";
            this.btnAddActor.UseVisualStyleBackColor = true;
            this.btnAddActor.Click += new System.EventHandler(this.btnAddActor_Click);
            // 
            // btnAddRating
            // 
            this.btnAddRating.Location = new System.Drawing.Point(639, 244);
            this.btnAddRating.Name = "btnAddRating";
            this.btnAddRating.Size = new System.Drawing.Size(149, 23);
            this.btnAddRating.TabIndex = 1;
            this.btnAddRating.Text = "Rating Ekle";
            this.btnAddRating.UseVisualStyleBackColor = true;
            this.btnAddRating.Click += new System.EventHandler(this.btnAddRating_Click);
            // 
            // btnDeleteMovie
            // 
            this.btnDeleteMovie.Location = new System.Drawing.Point(639, 305);
            this.btnDeleteMovie.Name = "btnDeleteMovie";
            this.btnDeleteMovie.Size = new System.Drawing.Size(149, 23);
            this.btnDeleteMovie.TabIndex = 2;
            this.btnDeleteMovie.Text = "Film Sil";
            this.btnDeleteMovie.UseVisualStyleBackColor = true;
            this.btnDeleteMovie.Click += new System.EventHandler(this.btnDeleteMovie_Click);
            // 
            // btnDeleteActor
            // 
            this.btnDeleteActor.Location = new System.Drawing.Point(639, 334);
            this.btnDeleteActor.Name = "btnDeleteActor";
            this.btnDeleteActor.Size = new System.Drawing.Size(149, 23);
            this.btnDeleteActor.TabIndex = 2;
            this.btnDeleteActor.Text = "Oyuncu Sil";
            this.btnDeleteActor.UseVisualStyleBackColor = true;
            this.btnDeleteActor.Click += new System.EventHandler(this.btnDeleteActor_Click);
            // 
            // btnDeleteRating
            // 
            this.btnDeleteRating.Location = new System.Drawing.Point(639, 371);
            this.btnDeleteRating.Name = "btnDeleteRating";
            this.btnDeleteRating.Size = new System.Drawing.Size(149, 23);
            this.btnDeleteRating.TabIndex = 2;
            this.btnDeleteRating.Text = "Rating Sil";
            this.btnDeleteRating.UseVisualStyleBackColor = true;
            this.btnDeleteRating.Click += new System.EventHandler(this.btnDeleteRating_Click);
            // 
            // dgvActors
            // 
            this.dgvActors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActors.Location = new System.Drawing.Point(25, 30);
            this.dgvActors.Name = "dgvActors";
            this.dgvActors.RowHeadersWidth = 51;
            this.dgvActors.RowTemplate.Height = 24;
            this.dgvActors.Size = new System.Drawing.Size(289, 179);
            this.dgvActors.TabIndex = 3;
            // 
            // btnListActors
            // 
            this.btnListActors.Location = new System.Drawing.Point(639, 93);
            this.btnListActors.Name = "btnListActors";
            this.btnListActors.Size = new System.Drawing.Size(149, 23);
            this.btnListActors.TabIndex = 4;
            this.btnListActors.Text = "Oyuncuları Listele";
            this.btnListActors.UseVisualStyleBackColor = true;
            this.btnListActors.Click += new System.EventHandler(this.btnListActors_Click);
            // 
            // dgvRatings
            // 
            this.dgvRatings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRatings.Location = new System.Drawing.Point(320, 30);
            this.dgvRatings.Name = "dgvRatings";
            this.dgvRatings.RowHeadersWidth = 51;
            this.dgvRatings.RowTemplate.Height = 24;
            this.dgvRatings.Size = new System.Drawing.Size(296, 179);
            this.dgvRatings.TabIndex = 5;
            // 
            // btnListRatings
            // 
            this.btnListRatings.Location = new System.Drawing.Point(639, 122);
            this.btnListRatings.Name = "btnListRatings";
            this.btnListRatings.Size = new System.Drawing.Size(149, 23);
            this.btnListRatings.TabIndex = 6;
            this.btnListRatings.Text = "Ratingleri Listele";
            this.btnListRatings.UseVisualStyleBackColor = true;
            this.btnListRatings.Click += new System.EventHandler(this.btnListRatings_Click);
            // 
            // btnSearchMovie
            // 
            this.btnSearchMovie.Location = new System.Drawing.Point(25, 449);
            this.btnSearchMovie.Name = "btnSearchMovie";
            this.btnSearchMovie.Size = new System.Drawing.Size(149, 23);
            this.btnSearchMovie.TabIndex = 7;
            this.btnSearchMovie.Text = "Film Ara";
            this.btnSearchMovie.UseVisualStyleBackColor = true;
            this.btnSearchMovie.Click += new System.EventHandler(this.btnSearchMovie_Click);
            // 
            // txtSearchMovie
            // 
            this.txtSearchMovie.Location = new System.Drawing.Point(25, 421);
            this.txtSearchMovie.Name = "txtSearchMovie";
            this.txtSearchMovie.Size = new System.Drawing.Size(149, 22);
            this.txtSearchMovie.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(674, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "LİSTELEME";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(675, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "EKLEME";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(689, 286);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "SİLME";
            // 
            // btnUpdateMovie
            // 
            this.btnUpdateMovie.Location = new System.Drawing.Point(818, 186);
            this.btnUpdateMovie.Name = "btnUpdateMovie";
            this.btnUpdateMovie.Size = new System.Drawing.Size(149, 23);
            this.btnUpdateMovie.TabIndex = 12;
            this.btnUpdateMovie.Text = "Film Güncelle";
            this.btnUpdateMovie.UseVisualStyleBackColor = true;
            this.btnUpdateMovie.Click += new System.EventHandler(this.btnUpdateMovie_Click);
            // 
            // btnUpdateActor
            // 
            this.btnUpdateActor.Location = new System.Drawing.Point(818, 214);
            this.btnUpdateActor.Name = "btnUpdateActor";
            this.btnUpdateActor.Size = new System.Drawing.Size(149, 23);
            this.btnUpdateActor.TabIndex = 13;
            this.btnUpdateActor.Text = "Oyuncu Güncelle";
            this.btnUpdateActor.UseVisualStyleBackColor = true;
            this.btnUpdateActor.Click += new System.EventHandler(this.btnUpdateActor_Click);
            // 
            // btnUpdateRating
            // 
            this.btnUpdateRating.Location = new System.Drawing.Point(818, 243);
            this.btnUpdateRating.Name = "btnUpdateRating";
            this.btnUpdateRating.Size = new System.Drawing.Size(149, 23);
            this.btnUpdateRating.TabIndex = 13;
            this.btnUpdateRating.Text = "Rating Güncelle";
            this.btnUpdateRating.UseVisualStyleBackColor = true;
            this.btnUpdateRating.Click += new System.EventHandler(this.btnUpdateRating_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(842, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "GÜNCELLEME";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(979, 558);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnUpdateRating);
            this.Controls.Add(this.btnUpdateActor);
            this.Controls.Add(this.btnUpdateMovie);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearchMovie);
            this.Controls.Add(this.btnSearchMovie);
            this.Controls.Add(this.btnListRatings);
            this.Controls.Add(this.dgvRatings);
            this.Controls.Add(this.btnListActors);
            this.Controls.Add(this.dgvActors);
            this.Controls.Add(this.btnDeleteRating);
            this.Controls.Add(this.btnDeleteActor);
            this.Controls.Add(this.btnDeleteMovie);
            this.Controls.Add(this.btnAddRating);
            this.Controls.Add(this.btnAddActor);
            this.Controls.Add(this.btnAddMovie);
            this.Controls.Add(this.btnListMovies);
            this.Controls.Add(this.dgvMovies);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Film Yönetim Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMovies;
        private System.Windows.Forms.Button btnListMovies;
        private System.Windows.Forms.Button btnAddMovie;
        private System.Windows.Forms.Button btnAddActor;
        private System.Windows.Forms.Button btnAddRating;
        private System.Windows.Forms.Button btnDeleteMovie;
        private System.Windows.Forms.Button btnDeleteActor;
        private System.Windows.Forms.Button btnDeleteRating;
        private System.Windows.Forms.DataGridView dgvActors;
        private System.Windows.Forms.Button btnListActors;
        private System.Windows.Forms.DataGridView dgvRatings;
        private System.Windows.Forms.Button btnListRatings;
        private System.Windows.Forms.Button btnSearchMovie;
        private System.Windows.Forms.TextBox txtSearchMovie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUpdateMovie;
        private System.Windows.Forms.Button btnUpdateActor;
        private System.Windows.Forms.Button btnUpdateRating;
        private System.Windows.Forms.Label label4;
    }
}

