using BetBetter.ClientDesktop.BusinessLogic;
using BetBetter.ClientDesktop.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BetBetter.ClientDesktop.Gui
{
    public partial class FormManageMatches : Form
    {
        private readonly MatchLogic _matchLogic;

        public FormManageMatches()
        {
            InitializeComponent();
            _matchLogic = new MatchLogic();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            await LoadMatchesAsync();
        }

        private async void buttonRefresh_Click(object? sender, EventArgs e)
        {
            await LoadMatchesAsync();
        }

        private async void buttonEditMatch_Click(object? sender, EventArgs e)
        {
            if (_listBoxMatches.SelectedItem is not Match selectedMatch)
            {
                _labelStatus.Text = "Select a match first";
                return;
            }

            using FormEditMatch editMatchForm = new(selectedMatch);
            if (editMatchForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _labelStatus.Text = "Saving...";
            _buttonEditMatch.Enabled = false;

            try
            {
                bool updated = await _matchLogic.UpdateMatchAsync(editMatchForm.UpdatedMatch);
                _labelStatus.Text = updated
                    ? "Match updated successfully"
                    : "Failure: Match could not be updated";

                if (updated)
                {
                    await LoadMatchesAsync();
                }
            }
            catch (Exception ex)
            {
                _labelStatus.Text = $"Failure: {ex.Message}";
            }
            finally
            {
                _buttonEditMatch.Enabled = true;
            }
        }

        private async Task LoadMatchesAsync()
        {
            _buttonRefresh.Enabled = false;
            _labelStatus.Text = "Loading...";
            _listBoxMatches.Items.Clear();

            try
            {
                IEnumerable<Match>? matches = await _matchLogic.GetAllMatchesAsync();

                if (matches == null)
                {
                    _labelStatus.Text = "Failure: An error happened";
                    return;
                }

                Match[] matchArray = matches.ToArray();
                foreach (Match match in matchArray)
                {
                    _listBoxMatches.Items.Add(match);
                }

                _labelStatus.Text = matchArray.Length > 0
                    ? $"Loaded {matchArray.Length} match(es)"
                    : "No matches found";
            }
            catch (Exception ex)
            {
                _labelStatus.Text = $"Failure: {ex.Message}";
            }
            finally
            {
                _buttonRefresh.Enabled = true;
            }
        }
    }
}
