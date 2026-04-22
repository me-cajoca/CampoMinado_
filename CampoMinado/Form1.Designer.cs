namespace CampoMinado
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlCampo = new System.Windows.Forms.Panel();
            this.lblMarcadores = new System.Windows.Forms.Label();
            this.lblNmrMarcadores = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnlCampo
            // 
            this.pnlCampo.Location = new System.Drawing.Point(12, 69);
            this.pnlCampo.Name = "pnlCampo";
            this.pnlCampo.Size = new System.Drawing.Size(561, 564);
            this.pnlCampo.TabIndex = 0;
            // 
            // lblMarcadores
            // 
            this.lblMarcadores.AutoSize = true;
            this.lblMarcadores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarcadores.Location = new System.Drawing.Point(8, 21);
            this.lblMarcadores.Name = "lblMarcadores";
            this.lblMarcadores.Size = new System.Drawing.Size(101, 20);
            this.lblMarcadores.TabIndex = 1;
            this.lblMarcadores.Text = "Marcadores: ";
            // 
            // lblNmrMarcadores
            // 
            this.lblNmrMarcadores.AutoSize = true;
            this.lblNmrMarcadores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNmrMarcadores.Location = new System.Drawing.Point(115, 21);
            this.lblNmrMarcadores.Name = "lblNmrMarcadores";
            this.lblNmrMarcadores.Size = new System.Drawing.Size(0, 20);
            this.lblNmrMarcadores.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(136, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "|>";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 643);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblNmrMarcadores);
            this.Controls.Add(this.lblMarcadores);
            this.Controls.Add(this.pnlCampo);
            this.Name = "Form1";
            this.Text = "Campo Minado";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlCampo;
        private System.Windows.Forms.Label lblMarcadores;
        private System.Windows.Forms.Label lblNmrMarcadores;
        private System.Windows.Forms.Label label1;
    }
}

