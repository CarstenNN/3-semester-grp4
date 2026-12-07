using BetBetter.ClientDesktop.BusinessLogic;
using BetBetter.ClientDesktop.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BetBetter.ClientDesktop.Gui
{
    public partial class FormAdmin : Form
    {
        private readonly AccountLogic _accountLogic;
        private readonly MatchLogic _matchLogic;

        public FormAdmin()
        {
            InitializeComponent();
            _accountLogic = new AccountLogic();
            _matchLogic = new MatchLogic();
        }

        private async void buttonAccountsAll_Click(object sender, EventArgs e)
        {
            string processText;
            listBoxAccounts.Items.Clear();

            IEnumerable<Account>? allAccounts = await _accountLogic.GetAllAccountsAsync();

            if (allAccounts != null)
            {
                if (allAccounts.Any())
                {
                    foreach (Account account in allAccounts)
                    {
                        listBoxAccounts.Items.Add(account);
                    }
                    processText = "Ok";
                }
                else
                {
                    processText = "No accounts found";
                }
            }
            else
            {
                processText = "Failure: An error happened";
            }

            labelProcess1.Text = processText;
        }

        private async void buttonMatchesAll_Click(object sender, EventArgs e)
        {
            string processText;
            listBoxAccounts.Items.Clear();

            IEnumerable<Match>? allMatches = await _matchLogic.GetAllMatchesAsync();

            if (allMatches != null)
            {
                if (allMatches.Any())
                {
                    foreach (Match match in allMatches)
                    {
                        listBoxMatches.Items.Add(match);
                    }
                    processText = "Ok";
                }
                else
                {
                    processText = "No matches found";
                }
            }
            else
            {
                processText = "Failure: An error happened";
            }

            labelProcess2.Text = processText;
        }

        private void ButtonManageMatches_Click(object? sender, EventArgs e)
        {
            using FormManageMatches manageMatchesForm = new();
            manageMatchesForm.ShowDialog(this);
        }
    }
}