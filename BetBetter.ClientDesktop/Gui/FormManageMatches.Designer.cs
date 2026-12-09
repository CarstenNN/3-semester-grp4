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
            _buttonRefresh = new Button();
            _buttonEditMatch = new Button();
            _listBoxMatches = new ListBox();
            _labelStatus = new Label();
            SuspendLayout();
            // 
            // _buttonRefresh
            // 
            _buttonRefresh.Location = new Point(20, 20);
            _buttonRefresh.Name = "_buttonRefresh";
            _buttonRefresh.Size = new Size(140, 34);
            _buttonRefresh.TabIndex = 0;
            _buttonRefresh.Text = "Get Matches";
            _buttonRefresh.UseVisualStyleBackColor = true;
            _buttonRefresh.Click += buttonRefresh_Click;
            // 
            // _buttonEditMatch
            // 
            _buttonEditMatch.Location = new Point(175, 20);
            _buttonEditMatch.Name = "_buttonEditMatch";
            _buttonEditMatch.Size = new Size(140, 34);
            _buttonEditMatch.TabIndex = 1;
            _buttonEditMatch.Text = "Edit Match";
            _buttonEditMatch.UseVisualStyleBackColor = true;
            _buttonEditMatch.Click += buttonEditMatch_Click;
            // 
            // _listBoxMatches
            // 
            _listBoxMatches.FormattingEnabled = true;
            _listBoxMatches.HorizontalScrollbar = true;
            _listBoxMatches.Location = new Point(20, 70);
            _listBoxMatches.Name = "_listBoxMatches";
            _listBoxMatches.Size = new Size(700, 279);
            _listBoxMatches.TabIndex = 2;
            // 
            // _labelStatus
            // 
            _labelStatus.AutoSize = true;
            _labelStatus.Location = new Point(20, 370);
            _labelStatus.Name = "_labelStatus";
            _labelStatus.Size = new Size(0, 25);
            _labelStatus.TabIndex = 3;
            // 
            // FormManageMatches
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 430);
            Controls.Add(_labelStatus);
            Controls.Add(_listBoxMatches);
            Controls.Add(_buttonEditMatch);
            Controls.Add(_buttonRefresh);
            Name = "FormManageMatches";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Matches";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
