namespace GraHyraxy
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnUstawienia = new System.Windows.Forms.Button();
            this.btnKoniec = new System.Windows.Forms.Button();
            this.btnWyniki = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(337, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "złap hyraxy";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(349, 121);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(105, 33);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnUstawienia
            // 
            this.btnUstawienia.Location = new System.Drawing.Point(349, 201);
            this.btnUstawienia.Name = "btnUstawienia";
            this.btnUstawienia.Size = new System.Drawing.Size(105, 38);
            this.btnUstawienia.TabIndex = 2;
            this.btnUstawienia.Text = "USTAWIENIA";
            this.btnUstawienia.UseVisualStyleBackColor = true;
            this.btnUstawienia.Click += new System.EventHandler(this.btnUstawienia_Click);
            // 
            // btnKoniec
            // 
            this.btnKoniec.Location = new System.Drawing.Point(349, 300);
            this.btnKoniec.Name = "btnKoniec";
            this.btnKoniec.Size = new System.Drawing.Size(115, 39);
            this.btnKoniec.TabIndex = 3;
            this.btnKoniec.Text = "KONIEC";
            this.btnKoniec.UseVisualStyleBackColor = true;
            this.btnKoniec.Click += new System.EventHandler(this.btnKoniec_Click);
            // 
            // btnWyniki
            // 
            this.btnWyniki.Location = new System.Drawing.Point(556, 352);
            this.btnWyniki.Name = "btnWyniki";
            this.btnWyniki.Size = new System.Drawing.Size(108, 45);
            this.btnWyniki.TabIndex = 4;
            this.btnWyniki.Text = "wyniki";
            this.btnWyniki.UseVisualStyleBackColor = true;
            this.btnWyniki.Click += new System.EventHandler(this.btnWyniki_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnWyniki);
            this.Controls.Add(this.btnKoniec);
            this.Controls.Add(this.btnUstawienia);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnUstawienia;
        private System.Windows.Forms.Button btnKoniec;
        private System.Windows.Forms.Button btnWyniki;
    }
}

