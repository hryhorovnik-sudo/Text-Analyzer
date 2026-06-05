namespace TextAnalyzer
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
            components = new System.ComponentModel.Container();
            rtbMain = new RichTextBox();
            btnOpen = new Button();
            btnSave = new Button();
            btnSearch = new Button();
            lblResult = new Label();
            lblStats = new Label();
            btnClear = new Button();
            autoSaveTimer = new System.Windows.Forms.Timer(components);
            btnThemeToggle = new Button();
            txtSearch = new TextBox();
            btnFindNext = new Button();
            txtReplaceFind = new TextBox();
            txtReplaceWith = new TextBox();
            btnReplace = new Button();
            btnAbout = new Button();
            SuspendLayout();
            // 
            // rtbMain
            // 
            rtbMain.Location = new Point(24, 179);
            rtbMain.Name = "rtbMain";
            rtbMain.Size = new Size(1322, 448);
            rtbMain.TabIndex = 0;
            rtbMain.Text = "";
            rtbMain.TextChanged += textBoxMain_TextChanged;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(24, 32);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(94, 29);
            btnOpen.TabIndex = 1;
            btnOpen.Text = "Відкрити";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += button1_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(144, 32);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 3;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1120, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(441, 34);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 20);
            lblResult.TabIndex = 8;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Location = new Point(572, 58);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(0, 20);
            lblStats.TabIndex = 9;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(24, 114);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 10;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnThemeToggle
            // 
            btnThemeToggle.Location = new Point(647, 12);
            btnThemeToggle.Name = "btnThemeToggle";
            btnThemeToggle.Size = new Size(94, 29);
            btnThemeToggle.TabIndex = 11;
            btnThemeToggle.Text = "Тема";
            btnThemeToggle.UseVisualStyleBackColor = true;
            btnThemeToggle.Click += btnTheme_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(989, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnFindNext
            // 
            btnFindNext.Location = new Point(1220, 36);
            btnFindNext.Name = "btnFindNext";
            btnFindNext.Size = new Size(94, 29);
            btnFindNext.TabIndex = 12;
            btnFindNext.Text = "Далі";
            btnFindNext.UseVisualStyleBackColor = true;
            btnFindNext.Click += btnFindNext_Click;
            // 
            // txtReplaceFind
            // 
            txtReplaceFind.Location = new Point(989, 101);
            txtReplaceFind.Name = "txtReplaceFind";
            txtReplaceFind.Size = new Size(125, 27);
            txtReplaceFind.TabIndex = 13;
            // 
            // txtReplaceWith
            // 
            txtReplaceWith.Location = new Point(989, 134);
            txtReplaceWith.Name = "txtReplaceWith";
            txtReplaceWith.Size = new Size(125, 27);
            txtReplaceWith.TabIndex = 14;
            // 
            // btnReplace
            // 
            btnReplace.Location = new Point(1120, 114);
            btnReplace.Name = "btnReplace";
            btnReplace.Size = new Size(94, 29);
            btnReplace.TabIndex = 15;
            btnReplace.Text = "Змінити";
            btnReplace.UseVisualStyleBackColor = true;
            btnReplace.Click += btnReplace_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(266, 32);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(94, 29);
            btnAbout.TabIndex = 16;
            btnAbout.Text = "ІНФО";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1372, 657);
            Controls.Add(btnAbout);
            Controls.Add(btnReplace);
            Controls.Add(txtReplaceWith);
            Controls.Add(txtReplaceFind);
            Controls.Add(btnFindNext);
            Controls.Add(btnThemeToggle);
            Controls.Add(btnClear);
            Controls.Add(lblStats);
            Controls.Add(lblResult);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnSave);
            Controls.Add(btnOpen);
            Controls.Add(rtbMain);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbMain;
        private Button btnOpen;
        private Button btnSave;
        private Button btnSearch;
        private Label lblResult;
        private Label lblStats;
        private Button btnClear;
        private System.Windows.Forms.Timer autoSaveTimer;
        private Button btnThemeToggle;
        private TextBox txtSearch;
        private Button btnFindNext;
        private TextBox txtReplaceFind;
        private TextBox txtReplaceWith;
        private Button btnReplace;
        private Button btnAbout;
    }
}
