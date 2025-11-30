namespace L1_Fotball
{
    partial class Form1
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.operationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFile2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.WhichTeamScoredMoreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ContainerWithGoalsinRange = new System.Windows.Forms.ToolStripMenuItem();
            this.sortToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeDefendersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFile3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insertToResultContainerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AtextBox = new System.Windows.Forms.TextBox();
            this.BtextBox = new System.Windows.Forms.TextBox();
            this.Alabel = new System.Windows.Forms.Label();
            this.Blabel = new System.Windows.Forms.Label();
            this.Results = new System.Windows.Forms.ListBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.GtextBox = new System.Windows.Forms.TextBox();
            this.Glabel = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.operationsToolStripMenuItem,
            this.closeToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // operationsToolStripMenuItem
            // 
            this.operationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.openFile2ToolStripMenuItem,
            this.WhichTeamScoredMoreToolStripMenuItem,
            this.ContainerWithGoalsinRange,
            this.sortToolStripMenuItem,
            this.removeDefendersToolStripMenuItem,
            this.openFile3ToolStripMenuItem,
            this.insertToResultContainerToolStripMenuItem});
            this.operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            this.operationsToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.operationsToolStripMenuItem.Text = "Operations";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.openToolStripMenuItem.Text = "OpenFile1";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // openFile2ToolStripMenuItem
            // 
            this.openFile2ToolStripMenuItem.Name = "openFile2ToolStripMenuItem";
            this.openFile2ToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.openFile2ToolStripMenuItem.Text = "OpenFile2";
            this.openFile2ToolStripMenuItem.Click += new System.EventHandler(this.openFile2ToolStripMenuItem_Click);
            // 
            // WhichTeamScoredMoreToolStripMenuItem
            // 
            this.WhichTeamScoredMoreToolStripMenuItem.Name = "WhichTeamScoredMoreToolStripMenuItem";
            this.WhichTeamScoredMoreToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.WhichTeamScoredMoreToolStripMenuItem.Text = "WhichTeamScoredMore";
            this.WhichTeamScoredMoreToolStripMenuItem.Click += new System.EventHandler(this.WhichTeamScoredMoreToolStripMenuItem_Click);
            // 
            // ContainerWithGoalsinRange
            // 
            this.ContainerWithGoalsinRange.Name = "ContainerWithGoalsinRange";
            this.ContainerWithGoalsinRange.Size = new System.Drawing.Size(223, 22);
            this.ContainerWithGoalsinRange.Text = "ContainerWithGoalsinRange";
            this.ContainerWithGoalsinRange.Click += new System.EventHandler(this.ContainerWithGoalsinRange_Click);
            // 
            // sortToolStripMenuItem
            // 
            this.sortToolStripMenuItem.Name = "sortToolStripMenuItem";
            this.sortToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.sortToolStripMenuItem.Text = "Sort";
            this.sortToolStripMenuItem.Click += new System.EventHandler(this.sortToolStripMenuItem_Click);
            // 
            // removeDefendersToolStripMenuItem
            // 
            this.removeDefendersToolStripMenuItem.Name = "removeDefendersToolStripMenuItem";
            this.removeDefendersToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.removeDefendersToolStripMenuItem.Text = "RemoveDefenders";
            this.removeDefendersToolStripMenuItem.Click += new System.EventHandler(this.removeDefendersToolStripMenuItem_Click);
            // 
            // openFile3ToolStripMenuItem
            // 
            this.openFile3ToolStripMenuItem.Name = "openFile3ToolStripMenuItem";
            this.openFile3ToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.openFile3ToolStripMenuItem.Text = "ReadFromFile3";
            this.openFile3ToolStripMenuItem.Click += new System.EventHandler(this.openFile3ToolStripMenuItem_Click);
            // 
            // insertToResultContainerToolStripMenuItem
            // 
            this.insertToResultContainerToolStripMenuItem.Name = "insertToResultContainerToolStripMenuItem";
            this.insertToResultContainerToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.insertToResultContainerToolStripMenuItem.Text = "InsertToResultContainer";
            this.insertToResultContainerToolStripMenuItem.Click += new System.EventHandler(this.insertToResultContainerToolStripMenuItem_Click);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.closeToolStripMenuItem.Text = "Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // AtextBox
            // 
            this.AtextBox.Location = new System.Drawing.Point(27, 25);
            this.AtextBox.Name = "AtextBox";
            this.AtextBox.Size = new System.Drawing.Size(86, 20);
            this.AtextBox.TabIndex = 2;
            // 
            // BtextBox
            // 
            this.BtextBox.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BtextBox.Location = new System.Drawing.Point(167, 25);
            this.BtextBox.Name = "BtextBox";
            this.BtextBox.Size = new System.Drawing.Size(86, 21);
            this.BtextBox.TabIndex = 3;
            // 
            // Alabel
            // 
            this.Alabel.AutoSize = true;
            this.Alabel.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Alabel.Location = new System.Drawing.Point(4, 34);
            this.Alabel.Name = "Alabel";
            this.Alabel.Size = new System.Drawing.Size(21, 15);
            this.Alabel.TabIndex = 4;
            this.Alabel.Text = "A:";
            // 
            // Blabel
            // 
            this.Blabel.AutoSize = true;
            this.Blabel.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Blabel.Location = new System.Drawing.Point(140, 34);
            this.Blabel.Name = "Blabel";
            this.Blabel.Size = new System.Drawing.Size(21, 15);
            this.Blabel.TabIndex = 5;
            this.Blabel.Text = "B:";
            // 
            // Results
            // 
            this.Results.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Results.FormattingEnabled = true;
            this.Results.ItemHeight = 15;
            this.Results.Location = new System.Drawing.Point(27, 68);
            this.Results.Name = "Results";
            this.Results.Size = new System.Drawing.Size(675, 349);
            this.Results.TabIndex = 6;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // GtextBox
            // 
            this.GtextBox.Location = new System.Drawing.Point(311, 25);
            this.GtextBox.Name = "GtextBox";
            this.GtextBox.Size = new System.Drawing.Size(86, 20);
            this.GtextBox.TabIndex = 7;
            // 
            // Glabel
            // 
            this.Glabel.AutoSize = true;
            this.Glabel.Location = new System.Drawing.Point(287, 33);
            this.Glabel.Name = "Glabel";
            this.Glabel.Size = new System.Drawing.Size(18, 13);
            this.Glabel.TabIndex = 8;
            this.Glabel.Text = "G:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Glabel);
            this.Controls.Add(this.GtextBox);
            this.Controls.Add(this.Results);
            this.Controls.Add(this.Blabel);
            this.Controls.Add(this.Alabel);
            this.Controls.Add(this.BtextBox);
            this.Controls.Add(this.AtextBox);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Form1";
            this.Text = "Fotball";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem operationsToolStripMenuItem;
        private System.Windows.Forms.TextBox AtextBox;
        private System.Windows.Forms.TextBox BtextBox;
        private System.Windows.Forms.Label Alabel;
        private System.Windows.Forms.Label Blabel;
        private System.Windows.Forms.ListBox Results;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openFile2ToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem WhichTeamScoredMoreToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ContainerWithGoalsinRange;
        private System.Windows.Forms.ToolStripMenuItem sortToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeDefendersToolStripMenuItem;
        private System.Windows.Forms.TextBox GtextBox;
        private System.Windows.Forms.Label Glabel;
        private System.Windows.Forms.ToolStripMenuItem insertToResultContainerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openFile3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
    }
}

