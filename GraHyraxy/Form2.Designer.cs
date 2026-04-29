namespace GraHyraxy
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelPlansza = new System.Windows.Forms.TableLayoutPanel();
            this.timerGlowny = new System.Windows.Forms.Timer(this.components);
            this.timerZnikacz = new System.Windows.Forms.Timer(this.components);
            this.timerSekundy = new System.Windows.Forms.Timer(this.components);
            this.lblStoper = new System.Windows.Forms.Label();
            this.panelPlansza.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPlansza
            // 
            this.panelPlansza.ColumnCount = 2;
            this.panelPlansza.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPlansza.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPlansza.Controls.Add(this.lblStoper, 0, 0);
            this.panelPlansza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlansza.Location = new System.Drawing.Point(0, 0);
            this.panelPlansza.Name = "panelPlansza";
            this.panelPlansza.RowCount = 2;
            this.panelPlansza.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPlansza.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelPlansza.Size = new System.Drawing.Size(800, 450);
            this.panelPlansza.TabIndex = 0;
            // 
            // lblStoper
            // 
            this.lblStoper.AutoSize = true;
            this.lblStoper.Location = new System.Drawing.Point(3, 0);
            this.lblStoper.Name = "lblStoper";
            this.lblStoper.Size = new System.Drawing.Size(51, 20);
            this.lblStoper.TabIndex = 1;
            this.lblStoper.Text = "label1";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelPlansza);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panelPlansza.ResumeLayout(false);
            this.panelPlansza.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel panelPlansza;
        private System.Windows.Forms.Timer timerGlowny;
        private System.Windows.Forms.Timer timerZnikacz;
        private System.Windows.Forms.Label lblStoper;
        private System.Windows.Forms.Timer timerSekundy;
    }
}