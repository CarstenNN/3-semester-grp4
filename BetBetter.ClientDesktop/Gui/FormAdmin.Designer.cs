namespace BetBetter.ClientDesktop.Gui
{
    partial class FormAdmin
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
            groupBox1 = new GroupBox();
            labelProcess1 = new Label();
            listBoxAccounts = new ListBox();
            buttonAccountsAll = new Button();
            groupBox2 = new GroupBox();
            labelProcessBettingGroups = new Label();
            buttonBettingGroupsAll = new Button();
            listBoxBettingGroups = new ListBox();
            buttonManageMatches = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelProcess1);
            groupBox1.Controls.Add(listBoxAccounts);
            groupBox1.Controls.Add(buttonAccountsAll);
            groupBox1.Location = new Point(27, 31);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(227, 188);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Accounts";
            // 
            // labelProcess1
            // 
            labelProcess1.AutoSize = true;
            labelProcess1.Location = new Point(4, 167);
            labelProcess1.Margin = new Padding(2, 0, 2, 0);
            labelProcess1.Name = "labelProcess1";
            labelProcess1.Size = new Size(0, 15);
            labelProcess1.TabIndex = 2;
            // 
            // listBoxAccounts
            // 
            listBoxAccounts.FormattingEnabled = true;
            listBoxAccounts.Location = new Point(4, 47);
            listBoxAccounts.Margin = new Padding(2);
            listBoxAccounts.Name = "listBoxAccounts";
            listBoxAccounts.Size = new Size(208, 124);
            listBoxAccounts.TabIndex = 1;
            // 
            // buttonAccountsAll
            // 
            buttonAccountsAll.Location = new Point(4, 23);
            buttonAccountsAll.Margin = new Padding(2);
            buttonAccountsAll.Name = "buttonAccountsAll";
            buttonAccountsAll.Size = new Size(97, 20);
            buttonAccountsAll.TabIndex = 0;
            buttonAccountsAll.Text = "Get Accounts";
            buttonAccountsAll.UseVisualStyleBackColor = true;
            buttonAccountsAll.Click += ButtonAccountsAll_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(labelProcessBettingGroups);
            groupBox2.Controls.Add(buttonBettingGroupsAll);
            groupBox2.Controls.Add(listBoxBettingGroups);
            groupBox2.Location = new Point(277, 31);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(232, 188);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Betting Groups";
            // 
            // labelProcessBettingGroups
            // 
            labelProcessBettingGroups.AutoSize = true;
            labelProcessBettingGroups.Location = new Point(4, 173);
            labelProcessBettingGroups.Margin = new Padding(2, 0, 2, 0);
            labelProcessBettingGroups.Name = "labelProcessBettingGroups";
            labelProcessBettingGroups.Size = new Size(0, 15);
            labelProcessBettingGroups.TabIndex = 4;
            // 
            // buttonBettingGroupsAll
            // 
            buttonBettingGroupsAll.Location = new Point(4, 23);
            buttonBettingGroupsAll.Margin = new Padding(2);
            buttonBettingGroupsAll.Name = "buttonBettingGroupsAll";
            buttonBettingGroupsAll.Size = new Size(94, 20);
            buttonBettingGroupsAll.TabIndex = 1;
            buttonBettingGroupsAll.Text = "Get Groups";
            buttonBettingGroupsAll.UseVisualStyleBackColor = true;
            buttonBettingGroupsAll.Click += ButtonBettingGroupsAll_Click;
            // 
            // listBoxBettingGroups
            // 
            listBoxBettingGroups.FormattingEnabled = true;
            listBoxBettingGroups.Location = new Point(4, 47);
            listBoxBettingGroups.Margin = new Padding(2);
            listBoxBettingGroups.Name = "listBoxBettingGroups";
            listBoxBettingGroups.Size = new Size(215, 124);
            listBoxBettingGroups.TabIndex = 0;
            // 
            // buttonManageMatches
            // 
            buttonManageMatches.Location = new Point(384, 7);
            buttonManageMatches.Margin = new Padding(2);
            buttonManageMatches.Name = "buttonManageMatches";
            buttonManageMatches.Size = new Size(126, 28);
            buttonManageMatches.TabIndex = 3;
            buttonManageMatches.Text = "Manage Matches";
            buttonManageMatches.UseVisualStyleBackColor = true;
            buttonManageMatches.Click += ButtonManageMatches_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 296);
            Controls.Add(buttonManageMatches);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "FormAdmin";
            Text = "Administration";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label labelProcess1;
        private ListBox listBoxAccounts;
        private Button buttonAccountsAll;
        private GroupBox groupBox2;
        private Button buttonBettingGroupsAll;
        private ListBox listBoxBettingGroups;
        private Label labelProcessBettingGroups;
        private Button buttonManageMatches;
    }
}