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
        private readonly BettingGroupLogic _bettingGroupLogic;
        private readonly MembershipLogic _membershipLogic;

        public FormAdmin()
        {
            InitializeComponent();
            _accountLogic = new AccountLogic();
            _bettingGroupLogic = new BettingGroupLogic();
            _membershipLogic = new MembershipLogic();
        }

        private async void ButtonAccountsAll_Click(object sender, EventArgs e)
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

        private async void ButtonBettingGroupsAll_Click(object sender, EventArgs e)
        {
            string processText;
            listBoxBettingGroups.Items.Clear();

            IEnumerable<BettingGroup>? allBettingGroups = await _bettingGroupLogic.GetAllBettingGroupsAsync();

            if (allBettingGroups != null)
            {
                if (allBettingGroups.Any())
                {
                    foreach (BettingGroup bettingGroup in allBettingGroups)
                    {
                        listBoxBettingGroups.Items.Add(bettingGroup);
                    }
                    processText = "Ok";
                }
                else
                {
                    processText = "No betting groups found";
                }
            }
            else
            {
                processText = "Failure: An error happened";
            }

            labelProcessBettingGroups.Text = processText;
        }

        private void ButtonManageMatches_Click(object? sender, EventArgs e)
        {
            using FormManageMatches manageMatchesForm = new();
            manageMatchesForm.ShowDialog(this);
        }
    }
}