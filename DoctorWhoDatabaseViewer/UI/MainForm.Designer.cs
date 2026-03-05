namespace DoctorWhoDatabaseViewer.UI
{
    partial class MainForm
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
            this.TardisPictureBox = new System.Windows.Forms.PictureBox();
            this.DoctorGroupBox = new System.Windows.Forms.GroupBox();
            this.EpisodeLabel = new System.Windows.Forms.Label();
            this.DoctorComboBox = new System.Windows.Forms.ComboBox();
            this.AgeLabel = new System.Windows.Forms.Label();
            this.DoctorPictureBox = new System.Windows.Forms.PictureBox();
            this.SeriesLabel = new System.Windows.Forms.Label();
            this.YearLabel = new System.Windows.Forms.Label();
            this.ActorLabel = new System.Windows.Forms.Label();
            this.FirstLabel = new System.Windows.Forms.Label();
            this.AgeHeaderLabel = new System.Windows.Forms.Label();
            this.SeriesHeaderLabel = new System.Windows.Forms.Label();
            this.YearHeaderLabel = new System.Windows.Forms.Label();
            this.ActorHeaderLabel = new System.Windows.Forms.Label();
            this.DoctorHeaderLabel = new System.Windows.Forms.Label();
            this.CompanionsGroupBox = new System.Windows.Forms.GroupBox();
            this.CompanionsListBox = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.QueryGroupBox = new System.Windows.Forms.GroupBox();
            this.LINQRadioButton = new System.Windows.Forms.RadioButton();
            this.SQLRadioButton = new System.Windows.Forms.RadioButton();
            this.StatusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.TardisPictureBox)).BeginInit();
            this.DoctorGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DoctorPictureBox)).BeginInit();
            this.CompanionsGroupBox.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.QueryGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // TardisPictureBox
            // 
            this.TardisPictureBox.Image = global::DoctorWhoDatabaseViewer.Properties.Resources.tardis;
            this.TardisPictureBox.Location = new System.Drawing.Point(1291, 66);
            this.TardisPictureBox.Name = "TardisPictureBox";
            this.TardisPictureBox.Size = new System.Drawing.Size(197, 335);
            this.TardisPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TardisPictureBox.TabIndex = 0;
            this.TardisPictureBox.TabStop = false;
            // 
            // DoctorGroupBox
            // 
            this.DoctorGroupBox.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.DoctorGroupBox.Controls.Add(this.EpisodeLabel);
            this.DoctorGroupBox.Controls.Add(this.DoctorComboBox);
            this.DoctorGroupBox.Controls.Add(this.AgeLabel);
            this.DoctorGroupBox.Controls.Add(this.DoctorPictureBox);
            this.DoctorGroupBox.Controls.Add(this.SeriesLabel);
            this.DoctorGroupBox.Controls.Add(this.YearLabel);
            this.DoctorGroupBox.Controls.Add(this.ActorLabel);
            this.DoctorGroupBox.Controls.Add(this.FirstLabel);
            this.DoctorGroupBox.Controls.Add(this.AgeHeaderLabel);
            this.DoctorGroupBox.Controls.Add(this.SeriesHeaderLabel);
            this.DoctorGroupBox.Controls.Add(this.YearHeaderLabel);
            this.DoctorGroupBox.Controls.Add(this.ActorHeaderLabel);
            this.DoctorGroupBox.Controls.Add(this.DoctorHeaderLabel);
            this.DoctorGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DoctorGroupBox.Location = new System.Drawing.Point(24, 48);
            this.DoctorGroupBox.Name = "DoctorGroupBox";
            this.DoctorGroupBox.Size = new System.Drawing.Size(571, 652);
            this.DoctorGroupBox.TabIndex = 0;
            this.DoctorGroupBox.TabStop = false;
            this.DoctorGroupBox.Text = "The Doctor";
            // 
            // EpisodeLabel
            // 
            this.EpisodeLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EpisodeLabel.Location = new System.Drawing.Point(31, 572);
            this.EpisodeLabel.Name = "EpisodeLabel";
            this.EpisodeLabel.Size = new System.Drawing.Size(505, 33);
            this.EpisodeLabel.TabIndex = 17;
            this.EpisodeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // DoctorComboBox
            // 
            this.DoctorComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.DoctorComboBox.DropDownWidth = 364;
            this.DoctorComboBox.FormattingEnabled = true;
            this.DoctorComboBox.Location = new System.Drawing.Point(172, 45);
            this.DoctorComboBox.Name = "DoctorComboBox";
            this.DoctorComboBox.Size = new System.Drawing.Size(364, 37);
            this.DoctorComboBox.TabIndex = 7;
            this.DoctorComboBox.TabStop = false;
            // 
            // AgeLabel
            // 
            this.AgeLabel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.AgeLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AgeLabel.Location = new System.Drawing.Point(172, 296);
            this.AgeLabel.Name = "AgeLabel";
            this.AgeLabel.Size = new System.Drawing.Size(97, 33);
            this.AgeLabel.TabIndex = 16;
            this.AgeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // DoctorPictureBox
            // 
            this.DoctorPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DoctorPictureBox.Location = new System.Drawing.Point(287, 175);
            this.DoctorPictureBox.Name = "DoctorPictureBox";
            this.DoctorPictureBox.Size = new System.Drawing.Size(249, 310);
            this.DoctorPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.DoctorPictureBox.TabIndex = 9;
            this.DoctorPictureBox.TabStop = false;
            // 
            // SeriesLabel
            // 
            this.SeriesLabel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.SeriesLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SeriesLabel.Location = new System.Drawing.Point(172, 233);
            this.SeriesLabel.Name = "SeriesLabel";
            this.SeriesLabel.Size = new System.Drawing.Size(97, 33);
            this.SeriesLabel.TabIndex = 15;
            this.SeriesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // YearLabel
            // 
            this.YearLabel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.YearLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.YearLabel.Location = new System.Drawing.Point(175, 175);
            this.YearLabel.Name = "YearLabel";
            this.YearLabel.Size = new System.Drawing.Size(97, 33);
            this.YearLabel.TabIndex = 14;
            this.YearLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ActorLabel
            // 
            this.ActorLabel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ActorLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ActorLabel.Location = new System.Drawing.Point(172, 116);
            this.ActorLabel.Name = "ActorLabel";
            this.ActorLabel.Size = new System.Drawing.Size(364, 33);
            this.ActorLabel.TabIndex = 13;
            // 
            // FirstLabel
            // 
            this.FirstLabel.AutoSize = true;
            this.FirstLabel.Location = new System.Drawing.Point(26, 521);
            this.FirstLabel.Name = "FirstLabel";
            this.FirstLabel.Size = new System.Drawing.Size(197, 29);
            this.FirstLabel.TabIndex = 5;
            this.FirstLabel.Text = "First full episode:";
            // 
            // AgeHeaderLabel
            // 
            this.AgeHeaderLabel.AutoSize = true;
            this.AgeHeaderLabel.Location = new System.Drawing.Point(26, 300);
            this.AgeHeaderLabel.Name = "AgeHeaderLabel";
            this.AgeHeaderLabel.Size = new System.Drawing.Size(138, 29);
            this.AgeHeaderLabel.TabIndex = 4;
            this.AgeHeaderLabel.Text = "Age at start:";
            // 
            // SeriesHeaderLabel
            // 
            this.SeriesHeaderLabel.AutoSize = true;
            this.SeriesHeaderLabel.Location = new System.Drawing.Point(26, 237);
            this.SeriesHeaderLabel.Name = "SeriesHeaderLabel";
            this.SeriesHeaderLabel.Size = new System.Drawing.Size(89, 29);
            this.SeriesHeaderLabel.TabIndex = 3;
            this.SeriesHeaderLabel.Text = "Series:";
            // 
            // YearHeaderLabel
            // 
            this.YearHeaderLabel.AutoSize = true;
            this.YearHeaderLabel.Location = new System.Drawing.Point(26, 175);
            this.YearHeaderLabel.Name = "YearHeaderLabel";
            this.YearHeaderLabel.Size = new System.Drawing.Size(70, 29);
            this.YearHeaderLabel.TabIndex = 2;
            this.YearHeaderLabel.Text = "Year:";
            // 
            // ActorHeaderLabel
            // 
            this.ActorHeaderLabel.AutoSize = true;
            this.ActorHeaderLabel.Location = new System.Drawing.Point(26, 120);
            this.ActorHeaderLabel.Name = "ActorHeaderLabel";
            this.ActorHeaderLabel.Size = new System.Drawing.Size(124, 29);
            this.ActorHeaderLabel.TabIndex = 1;
            this.ActorHeaderLabel.Text = "Played by:";
            // 
            // DoctorHeaderLabel
            // 
            this.DoctorHeaderLabel.AutoSize = true;
            this.DoctorHeaderLabel.Location = new System.Drawing.Point(26, 53);
            this.DoctorHeaderLabel.Name = "DoctorHeaderLabel";
            this.DoctorHeaderLabel.Size = new System.Drawing.Size(90, 29);
            this.DoctorHeaderLabel.TabIndex = 0;
            this.DoctorHeaderLabel.Text = "Doctor:";
            // 
            // CompanionsGroupBox
            // 
            this.CompanionsGroupBox.Controls.Add(this.CompanionsListBox);
            this.CompanionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CompanionsGroupBox.Location = new System.Drawing.Point(611, 48);
            this.CompanionsGroupBox.Name = "CompanionsGroupBox";
            this.CompanionsGroupBox.Size = new System.Drawing.Size(652, 652);
            this.CompanionsGroupBox.TabIndex = 2;
            this.CompanionsGroupBox.TabStop = false;
            this.CompanionsGroupBox.Text = "Companions and their first episode with this Doctor:Doctor:";
            // 
            // CompanionsListBox
            // 
            this.CompanionsListBox.FormattingEnabled = true;
            this.CompanionsListBox.ItemHeight = 29;
            this.CompanionsListBox.Location = new System.Drawing.Point(24, 58);
            this.CompanionsListBox.Name = "CompanionsListBox";
            this.CompanionsListBox.Size = new System.Drawing.Size(603, 584);
            this.CompanionsListBox.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1512, 33);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(54, 29);
            this.toolStripMenuItem1.Text = "File";
            // 
            // ExitToolStripMenuItem
            // 
            this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            this.ExitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.ExitToolStripMenuItem.Size = new System.Drawing.Size(206, 34);
            this.ExitToolStripMenuItem.Text = "Exit";
            // 
            // QueryGroupBox
            // 
            this.QueryGroupBox.Controls.Add(this.LINQRadioButton);
            this.QueryGroupBox.Controls.Add(this.SQLRadioButton);
            this.QueryGroupBox.Location = new System.Drawing.Point(1291, 421);
            this.QueryGroupBox.Name = "QueryGroupBox";
            this.QueryGroupBox.Size = new System.Drawing.Size(197, 131);
            this.QueryGroupBox.TabIndex = 4;
            this.QueryGroupBox.TabStop = false;
            this.QueryGroupBox.Text = "Query";
            // 
            // LINQRadioButton
            // 
            this.LINQRadioButton.AutoSize = true;
            this.LINQRadioButton.Location = new System.Drawing.Point(21, 85);
            this.LINQRadioButton.Name = "LINQRadioButton";
            this.LINQRadioButton.Size = new System.Drawing.Size(156, 24);
            this.LINQRadioButton.TabIndex = 1;
            this.LINQRadioButton.Text = "Solve using LINQ";
            this.LINQRadioButton.UseVisualStyleBackColor = true;
            // 
            // SQLRadioButton
            // 
            this.SQLRadioButton.AutoSize = true;
            this.SQLRadioButton.Checked = true;
            this.SQLRadioButton.Location = new System.Drawing.Point(21, 43);
            this.SQLRadioButton.Name = "SQLRadioButton";
            this.SQLRadioButton.Size = new System.Drawing.Size(151, 24);
            this.SQLRadioButton.TabIndex = 0;
            this.SQLRadioButton.TabStop = true;
            this.SQLRadioButton.Text = "Solve using SQL";
            this.SQLRadioButton.UseVisualStyleBackColor = true;
            // 
            // StatusLabel
            // 
            this.StatusLabel.Location = new System.Drawing.Point(24, 728);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(1464, 23);
            this.StatusLabel.TabIndex = 5;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1512, 760);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.QueryGroupBox);
            this.Controls.Add(this.CompanionsGroupBox);
            this.Controls.Add(this.DoctorGroupBox);
            this.Controls.Add(this.TardisPictureBox);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Doctor and Companions";
            ((System.ComponentModel.ISupportInitialize)(this.TardisPictureBox)).EndInit();
            this.DoctorGroupBox.ResumeLayout(false);
            this.DoctorGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DoctorPictureBox)).EndInit();
            this.CompanionsGroupBox.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.QueryGroupBox.ResumeLayout(false);
            this.QueryGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox TardisPictureBox;
        private System.Windows.Forms.GroupBox DoctorGroupBox;
        private System.Windows.Forms.GroupBox CompanionsGroupBox;
        private System.Windows.Forms.Label FirstLabel;
        private System.Windows.Forms.Label AgeHeaderLabel;
        private System.Windows.Forms.Label SeriesHeaderLabel;
        private System.Windows.Forms.Label YearHeaderLabel;
        private System.Windows.Forms.Label ActorHeaderLabel;
        private System.Windows.Forms.Label DoctorHeaderLabel;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.PictureBox DoctorPictureBox;
        private System.Windows.Forms.Label SeriesLabel;
        private System.Windows.Forms.Label YearLabel;
        private System.Windows.Forms.Label ActorLabel;
        private System.Windows.Forms.Label AgeLabel;
        private System.Windows.Forms.ComboBox DoctorComboBox;
        private System.Windows.Forms.Label EpisodeLabel;
        private System.Windows.Forms.ListBox CompanionsListBox;
        private System.Windows.Forms.GroupBox QueryGroupBox;
        private System.Windows.Forms.RadioButton LINQRadioButton;
        private System.Windows.Forms.RadioButton SQLRadioButton;
        private System.Windows.Forms.Label StatusLabel;
    }
}

