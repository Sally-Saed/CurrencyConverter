using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace تحويل_العملات.Forms
{
    partial class FavoritesForm
    {
        private IContainer components = null;

        private Label lblTitle;
        private Button btnUsePair;
        private Label lblInstruction;
        private Button btnDeleteFavorite;
        private DataGridView dgvFavorites;
        private DataGridViewTextBoxColumn FromCurrency;
        private DataGridViewTextBoxColumn ToCurrency;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();

            this.dgvFavorites = new DataGridView();
            this.FromCurrency = new DataGridViewTextBoxColumn();
            this.ToCurrency = new DataGridViewTextBoxColumn();

            this.lblTitle = new Label();
            this.btnUsePair = new Button();
            this.lblInstruction = new Label();
            this.btnDeleteFavorite = new Button();

            ((ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Tahoma", 19.8F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.MidnightBlue;
            this.lblTitle.Location = new Point(75, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(310, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحويلات المفضلة";

            // btnUsePair
            this.btnUsePair.BackColor = Color.MidnightBlue;
            this.btnUsePair.Font = new Font("Tahoma", 10.8F, FontStyle.Regular);
            this.btnUsePair.ForeColor = Color.White;
            this.btnUsePair.Location = new Point(116, 81);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new Size(179, 40);
            this.btnUsePair.TabIndex = 1;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.UseVisualStyleBackColor = false;
            this.btnUsePair.Click += new System.EventHandler(this.btnUsePair_Click);

            // btnDeleteFavorite
            this.btnDeleteFavorite.BackColor = Color.MidnightBlue;
            this.btnDeleteFavorite.Font = new Font("Tahoma", 10.8F, FontStyle.Regular);
            this.btnDeleteFavorite.ForeColor = Color.White;
            this.btnDeleteFavorite.Location = new Point(305, 81);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new Size(179, 40);
            this.btnDeleteFavorite.TabIndex = 2;
            this.btnDeleteFavorite.Text = "حذف المحدد";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            this.btnDeleteFavorite.Click += new System.EventHandler(this.btnDeleteFavorite_Click);

            // dgvFavorites
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoGenerateColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = Color.White;
            this.dgvFavorites.BorderStyle = BorderStyle.FixedSingle;
            this.dgvFavorites.ColumnHeadersHeight = 40;
            this.dgvFavorites.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFavorites.Columns.AddRange(new DataGridViewColumn[]
            {
            this.FromCurrency,
            this.ToCurrency
            });
            this.dgvFavorites.GridColor = Color.LightGray;
            this.dgvFavorites.Location = new Point(93, 135);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowTemplate.Height = 35;
            this.dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new Size(623, 256);
            this.dgvFavorites.TabIndex = 3;
            this.dgvFavorites.RightToLeft = RightToLeft.Yes;
            this.dgvFavorites.CellDoubleClick +=
                new DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);

            // FromCurrency
            this.FromCurrency.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.FromCurrency.DataPropertyName = "FromCurrency";
            this.FromCurrency.HeaderText = "من عملة";
            this.FromCurrency.MinimumWidth = 6;
            this.FromCurrency.Name = "FromCurrency";
            this.FromCurrency.ReadOnly = true;

            // ToCurrency
            this.ToCurrency.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.ToCurrency.DataPropertyName = "ToCurrency";
            this.ToCurrency.HeaderText = "إلى عملة";
            this.ToCurrency.MinimumWidth = 6;
            this.ToCurrency.Name = "ToCurrency";
            this.ToCurrency.ReadOnly = true;

            // lblInstruction
            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Font = new Font("Tahoma", 12F, FontStyle.Regular);
            this.lblInstruction.ForeColor = Color.MidnightBlue;
            this.lblInstruction.Location = new Point(113, 410);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new Size(318, 24);
            this.lblInstruction.TabIndex = 4;
            this.lblInstruction.Text = "انقر مرتين على الصف لاستخدام الزوج";

            // FavoritesForm
            this.AutoScaleDimensions = new SizeF(7F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(800, 450);

            this.Controls.Add(this.btnDeleteFavorite);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.lblTitle);

            this.Name = "FavoritesForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "التحويلات المفضلة";

            ((ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}