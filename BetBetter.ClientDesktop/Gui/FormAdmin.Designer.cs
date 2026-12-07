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
            labelProcess2 = new Label();
            button1 = new Button();
            listBoxMatches = new ListBox();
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
            groupBox1.Location = new Point(39, 51);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(292, 327);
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
            listBoxAccounts.Size = new Size(261, 179);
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
            groupBox2.Controls.Add(labelProcess2);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(listBoxMatches);
            groupBox2.Location = new Point(396, 51);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(332, 327);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Matches";
            // 
            // labelProcess2
            // 
            labelProcess2.AutoSize = true;
            labelProcess2.Location = new Point(32, 289);
            labelProcess2.Name = "labelProcess2";
            labelProcess2.Size = new Size(0, 25);
            labelProcess2.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(6, 39);
            button1.Name = "button1";
            button1.Size = new Size(131, 34);
            button1.TabIndex = 1;
            button1.Text = "Get Matches";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonMatchesAll_Click;
            // 
            // listBoxMatches
            // 
            listBoxMatches.FormattingEnabled = true;
            listBoxMatches.Location = new Point(6, 79);
            listBoxMatches.Name = "listBoxMatches";
            listBoxMatches.Size = new Size(306, 179);
            listBoxMatches.TabIndex = 0;
            // 
            // buttonManageMatches
            // 
            buttonManageMatches.Location = new Point(402, 384);
            buttonManageMatches.Name = "buttonManageMatches";
            buttonManageMatches.Size = new Size(112, 34);
            buttonManageMatches.TabIndex = 2;
            buttonManageMatches.Text = "Manage Matches";
            buttonManageMatches.UseVisualStyleBackColor = true;
            buttonManageMatches.Click += ButtonManageMatches_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonManageMatches);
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
        private Button button1;
        private ListBox listBoxMatches;
        private Label labelProcess2;
        private Button buttonManageMatches;
    }
}