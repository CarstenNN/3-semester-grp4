namespace BetBetter.ClientDesktop.Gui
{
    partial class FormManageMatches
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button _buttonRefresh;
        private System.Windows.Forms.Button _buttonEditMatch;
        private System.Windows.Forms.ListBox _listBoxMatches;
        private System.Windows.Forms.Label _labelStatus;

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
            _buttonRefresh = new System.Windows.Forms.Button();
            _buttonEditMatch = new System.Windows.Forms.Button();
            _listBoxMatches = new System.Windows.Forms.ListBox();
            _labelStatus = new System.Windows.Forms.Label();
            SuspendLayout();
            //
            // _buttonRefresh
            //
            _buttonRefresh.Location = new System.Drawing.Point(20, 20);
            _buttonRefresh.Name = "_buttonRefresh";
            _buttonRefresh.Size = new System.Drawing.Size(140, 34);
            _buttonRefresh.TabIndex = 0;
            _buttonRefresh.Text = "Get Matches";
            _buttonRefresh.UseVisualStyleBackColor = true;
            _buttonRefresh.Click += buttonRefresh_Click;
            //
            // _buttonEditMatch
            //
            _buttonEditMatch.Location = new System.Drawing.Point(175, 20);
            _buttonEditMatch.Name = "_buttonEditMatch";
            _buttonEditMatch.Size = new System.Drawing.Size(140, 34);
            _buttonEditMatch.TabIndex = 1;
            _buttonEditMatch.Text = "Ret en kamp";
            _buttonEditMatch.UseVisualStyleBackColor = true;
            _buttonEditMatch.Click += buttonEditMatch_Click;
            //
            // _listBoxMatches
            //
            _listBoxMatches.FormattingEnabled = true;
            _listBoxMatches.HorizontalScrollbar = true;
            _listBoxMatches.Location = new System.Drawing.Point(20, 70);
            _listBoxMatches.Name = "_listBoxMatches";
            _listBoxMatches.Size = new System.Drawing.Size(700, 280);
            _listBoxMatches.TabIndex = 2;
            //
            // _labelStatus
            //
            _labelStatus.AutoSize = true;
            _labelStatus.Location = new System.Drawing.Point(20, 370);
            _labelStatus.Name = "_labelStatus";
            _labelStatus.Size = new System.Drawing.Size(0, 25);
            _labelStatus.TabIndex = 3;
            //
            // FormManageMatches
            //
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 430);
            Controls.Add(_labelStatus);
            Controls.Add(_listBoxMatches);
            Controls.Add(_buttonEditMatch);
            Controls.Add(_buttonRefresh);
            Name = "FormManageMatches";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Matches";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
