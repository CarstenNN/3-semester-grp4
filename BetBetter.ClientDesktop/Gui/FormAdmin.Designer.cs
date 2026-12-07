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
            listBoxDemoResult = new ListBox();
            buttonTestDemo = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelProcess1);
            groupBox1.Controls.Add(listBoxAccounts);
            groupBox1.Controls.Add(buttonAccountsAll);
            groupBox1.Location = new Point(39, 51);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(324, 264);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Accounts";
            // 
            // labelProcess1
            // 
            labelProcess1.AutoSize = true;
            labelProcess1.Location = new Point(6, 279);
            labelProcess1.Name = "labelProcess1";
            labelProcess1.Size = new Size(0, 25);
            labelProcess1.TabIndex = 2;
            // 
            // listBoxAccounts
            // 
            listBoxAccounts.FormattingEnabled = true;
            listBoxAccounts.Location = new Point(6, 79);
            listBoxAccounts.Name = "listBoxAccounts";
            listBoxAccounts.Size = new Size(295, 179);
            listBoxAccounts.TabIndex = 1;
            // 
            // buttonAccountsAll
            // 
            buttonAccountsAll.Location = new Point(6, 39);
            buttonAccountsAll.Name = "buttonAccountsAll";
            buttonAccountsAll.Size = new Size(139, 34);
            buttonAccountsAll.TabIndex = 0;
            buttonAccountsAll.Text = "Get Accounts";
            buttonAccountsAll.UseVisualStyleBackColor = true;
            buttonAccountsAll.Click += buttonAccountsAll_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(labelProcessBettingGroups);
            groupBox2.Controls.Add(buttonBettingGroupsAll);
            groupBox2.Controls.Add(listBoxBettingGroups);
            groupBox2.Location = new Point(396, 51);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(332, 264);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Betting Groups";
            // 
            // labelProcessBettingGroups
            // 
            labelProcessBettingGroups.AutoSize = true;
            labelProcessBettingGroups.Location = new Point(6, 289);
            labelProcessBettingGroups.Name = "labelProcessBettingGroups";
            labelProcessBettingGroups.Size = new Size(0, 25);
            labelProcessBettingGroups.TabIndex = 4;
            // 
            // buttonBettingGroupsAll
            // 
            buttonBettingGroupsAll.Location = new Point(6, 39);
            buttonBettingGroupsAll.Name = "buttonBettingGroupsAll";
            buttonBettingGroupsAll.Size = new Size(135, 34);
            buttonBettingGroupsAll.TabIndex = 1;
            buttonBettingGroupsAll.Text = "Get Groups";
            buttonBettingGroupsAll.UseVisualStyleBackColor = true;
            buttonBettingGroupsAll.Click += buttonBettingGroupsAll_Click;
            // 
            // listBoxBettingGroups
            // 
            listBoxBettingGroups.FormattingEnabled = true;
            listBoxBettingGroups.Location = new Point(6, 79);
            listBoxBettingGroups.Name = "listBoxBettingGroups";
            listBoxBettingGroups.Size = new Size(306, 179);
            listBoxBettingGroups.TabIndex = 0;
            // 
            // buttonManageMatches
            // 
            buttonManageMatches.Location = new Point(548, 11);
            buttonManageMatches.Name = "buttonManageMatches";
            buttonManageMatches.Size = new Size(180, 34);
            buttonManageMatches.TabIndex = 3;
            buttonManageMatches.Text = "Manage Matches";
            buttonManageMatches.UseVisualStyleBackColor = true;
            buttonManageMatches.Click += ButtonManageMatches_Click;
            // 
            // listBoxDemoResult
            // 
            listBoxDemoResult.FormattingEnabled = true;
            listBoxDemoResult.Location = new Point(48, 354);
            listBoxDemoResult.Name = "listBoxDemoResult";
            listBoxDemoResult.Size = new Size(660, 129);
            listBoxDemoResult.TabIndex = 2;
            // 
            // buttonTestDemo
            // 
            buttonTestDemo.Location = new Point(45, 315);
            buttonTestDemo.Name = "buttonTestDemo";
            buttonTestDemo.Size = new Size(112, 34);
            buttonTestDemo.TabIndex = 3;
            buttonTestDemo.Text = "Test demo";
            buttonTestDemo.UseVisualStyleBackColor = true;
            buttonTestDemo.Click += ButtonTestDemo_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 494);
            Controls.Add(buttonManageMatches);
            Controls.Add(buttonTestDemo);
            Controls.Add(listBoxDemoResult);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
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
        private ListBox listBoxDemoResult;
        private Button buttonTestDemo;
    }
}