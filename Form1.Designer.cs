namespace DnDDiceRoller
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDiceType = new System.Windows.Forms.Label();
            this.cmbDiceType = new System.Windows.Forms.ComboBox();
            this.lblNumberOfDice = new System.Windows.Forms.Label();
            this.txtNumberOfDice = new System.Windows.Forms.TextBox();
            this.lblModifier = new System.Windows.Forms.Label();
            this.txtModifier = new System.Windows.Forms.TextBox();
            this.btnRollDice = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.lblResults = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblDiceType
            //
            this.lblDiceType.AutoSize = true;
            this.lblDiceType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiceType.Location = new System.Drawing.Point(30, 30);
            this.lblDiceType.Name = "lblDiceType";
            this.lblDiceType.Size = new System.Drawing.Size(78, 19);
            this.lblDiceType.TabIndex = 0;
            this.lblDiceType.Text = "Dice Type:";
            //
            // cmbDiceType
            //
            this.cmbDiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiceType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDiceType.FormattingEnabled = true;
            this.cmbDiceType.Location = new System.Drawing.Point(180, 27);
            this.cmbDiceType.Name = "cmbDiceType";
            this.cmbDiceType.Size = new System.Drawing.Size(150, 25);
            this.cmbDiceType.TabIndex = 1;
            //
            // lblNumberOfDice
            //
            this.lblNumberOfDice.AutoSize = true;
            this.lblNumberOfDice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNumberOfDice.Location = new System.Drawing.Point(30, 75);
            this.lblNumberOfDice.Name = "lblNumberOfDice";
            this.lblNumberOfDice.Size = new System.Drawing.Size(124, 19);
            this.lblNumberOfDice.TabIndex = 2;
            this.lblNumberOfDice.Text = "Number of Dice:";
            //
            // txtNumberOfDice
            //
            this.txtNumberOfDice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumberOfDice.Location = new System.Drawing.Point(180, 72);
            this.txtNumberOfDice.Name = "txtNumberOfDice";
            this.txtNumberOfDice.Size = new System.Drawing.Size(150, 25);
            this.txtNumberOfDice.TabIndex = 3;
            //
            // lblModifier
            //
            this.lblModifier.AutoSize = true;
            this.lblModifier.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblModifier.Location = new System.Drawing.Point(30, 120);
            this.lblModifier.Name = "lblModifier";
            this.lblModifier.Size = new System.Drawing.Size(72, 19);
            this.lblModifier.TabIndex = 4;
            this.lblModifier.Text = "Modifier:";
            //
            // txtModifier
            //
            this.txtModifier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtModifier.Location = new System.Drawing.Point(180, 117);
            this.txtModifier.Name = "txtModifier";
            this.txtModifier.Size = new System.Drawing.Size(150, 25);
            this.txtModifier.TabIndex = 5;
            this.txtModifier.Text = "0";
            //
            // btnRollDice
            //
            this.btnRollDice.BackColor = System.Drawing.Color.LightGreen;
            this.btnRollDice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRollDice.Location = new System.Drawing.Point(30, 170);
            this.btnRollDice.Name = "btnRollDice";
            this.btnRollDice.Size = new System.Drawing.Size(140, 40);
            this.btnRollDice.TabIndex = 6;
            this.btnRollDice.Text = "Roll Dice";
            this.btnRollDice.UseVisualStyleBackColor = false;
            this.btnRollDice.Click += new System.EventHandler(this.btnRollDice_Click);
            //
            // btnExit
            //
            this.btnExit.BackColor = System.Drawing.Color.LightCoral;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExit.Location = new System.Drawing.Point(190, 170);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(140, 40);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // txtResults
            //
            this.txtResults.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtResults.Location = new System.Drawing.Point(30, 255);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(500, 250);
            this.txtResults.TabIndex = 8;
            //
            // lblResults
            //
            this.lblResults.AutoSize = true;
            this.lblResults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResults.Location = new System.Drawing.Point(30, 230);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(62, 19);
            this.lblResults.TabIndex = 9;
            this.lblResults.Text = "Results:";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 530);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRollDice);
            this.Controls.Add(this.txtModifier);
            this.Controls.Add(this.lblModifier);
            this.Controls.Add(this.txtNumberOfDice);
            this.Controls.Add(this.lblNumberOfDice);
            this.Controls.Add(this.cmbDiceType);
            this.Controls.Add(this.lblDiceType);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "D&D Dice Roller";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDiceType;
        private System.Windows.Forms.ComboBox cmbDiceType;
        private System.Windows.Forms.Label lblNumberOfDice;
        private System.Windows.Forms.TextBox txtNumberOfDice;
        private System.Windows.Forms.Label lblModifier;
        private System.Windows.Forms.TextBox txtModifier;
        private System.Windows.Forms.Button btnRollDice;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Label lblResults;
    }
}
