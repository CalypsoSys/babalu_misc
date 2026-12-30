namespace CodeWinDiffer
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this._code1Txt = new System.Windows.Forms.RichTextBox();
            this._code2Txt = new System.Windows.Forms.RichTextBox();
            this._diffBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this._diffTxt = new System.Windows.Forms.TextBox();
            this._sortChk = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            //
            // splitContainer1
            //
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(1, 1);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.Controls.Add(this._code1Txt);
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.Controls.Add(this._code2Txt);
            this.splitContainer1.Size = new System.Drawing.Size(1109, 524);
            this.splitContainer1.SplitterDistance = 262;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            //
            // _code1Txt
            //
            this._code1Txt.Dock = System.Windows.Forms.DockStyle.Fill;
            this._code1Txt.Location = new System.Drawing.Point(0, 0);
            this._code1Txt.Margin = new System.Windows.Forms.Padding(4);
            this._code1Txt.Name = "_code1Txt";
            this._code1Txt.Size = new System.Drawing.Size(1109, 262);
            this._code1Txt.TabIndex = 0;
            this._code1Txt.Text = "";
            //
            // _code2Txt
            //
            this._code2Txt.Dock = System.Windows.Forms.DockStyle.Fill;
            this._code2Txt.Location = new System.Drawing.Point(0, 0);
            this._code2Txt.Margin = new System.Windows.Forms.Padding(4);
            this._code2Txt.Name = "_code2Txt";
            this._code2Txt.Size = new System.Drawing.Size(1109, 257);
            this._code2Txt.TabIndex = 0;
            this._code2Txt.Text = "";
            //
            // _diffBtn
            //
            this._diffBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._diffBtn.Location = new System.Drawing.Point(998, 535);
            this._diffBtn.Margin = new System.Windows.Forms.Padding(4);
            this._diffBtn.Name = "_diffBtn";
            this._diffBtn.Size = new System.Drawing.Size(100, 28);
            this._diffBtn.TabIndex = 1;
            this._diffBtn.Text = "Diff...";
            this._diffBtn.UseVisualStyleBackColor = true;
            this._diffBtn.Click += new System.EventHandler(this.button1_Click);
            //
            // label1
            //
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 539);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Diff";
            //
            // _diffTxt
            //
            this._diffTxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._diffTxt.Location = new System.Drawing.Point(71, 535);
            this._diffTxt.Margin = new System.Windows.Forms.Padding(4);
            this._diffTxt.Name = "_diffTxt";
            this._diffTxt.Size = new System.Drawing.Size(821, 22);
            this._diffTxt.TabIndex = 3;

            //
            // _sortChk
            //
            this._sortChk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._sortChk.AutoSize = true;
            this._sortChk.Location = new System.Drawing.Point(927, 539);
            this._sortChk.Name = "_sortChk";
            this._sortChk.Size = new System.Drawing.Size(53, 20);
            this._sortChk.TabIndex = 4;
            this._sortChk.Text = "Sort";
            this._sortChk.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 567);
            this.Controls.Add(this._sortChk);
            this.Controls.Add(this._diffTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._diffBtn);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Code WinDiff";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.RichTextBox _code1Txt;
        private System.Windows.Forms.RichTextBox _code2Txt;
        private System.Windows.Forms.Button _diffBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _diffTxt;
        private System.Windows.Forms.CheckBox _sortChk;
    }
}
