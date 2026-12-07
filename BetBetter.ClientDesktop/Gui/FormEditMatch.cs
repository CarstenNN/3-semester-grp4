using BetBetter.ClientDesktop.Model;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BetBetter.ClientDesktop.Gui
{
    public class FormEditMatch : Form
    {
        private readonly TextBox _team1IdTextBox = new();
        private readonly TextBox _team2IdTextBox = new();
        private readonly DateTimePicker _kickoffPicker = new();
        private readonly TextBox _odds1TextBox = new();
        private readonly TextBox _oddsXTextBox = new();
        private readonly TextBox _odds2TextBox = new();
        private readonly TextBox _finalResultTextBox = new();

        public Match UpdatedMatch { get; private set; }

        public FormEditMatch(Match match)
        {
            UpdatedMatch = new Match
            {
                Id = match.Id,
                Team1Id = match.Team1Id,
                Team2Id = match.Team2Id,
                Kickoff = match.Kickoff,
                Odds1 = match.Odds1,
                OddsX = match.OddsX,
                Odds2 = match.Odds2,
                FinalResult = match.FinalResult
            };

            Text = "Ret en kamp";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            AddField("Hold 1 ID", _team1IdTextBox, 20, match.Team1Id.ToString());
            AddField("Hold 2 ID", _team2IdTextBox, 60, match.Team2Id.ToString());
            AddField("Kickoff", _kickoffPicker, 100, null);
            AddField("Odds 1", _odds1TextBox, 140, match.Odds1.ToString(CultureInfo.InvariantCulture));
            AddField("Odds X", _oddsXTextBox, 180, match.OddsX.ToString(CultureInfo.InvariantCulture));
            AddField("Odds 2", _odds2TextBox, 220, match.Odds2.ToString(CultureInfo.InvariantCulture));
            AddField("Slutresultat", _finalResultTextBox, 260, match.FinalResult);

            _kickoffPicker.Format = DateTimePickerFormat.Custom;
            _kickoffPicker.CustomFormat = "yyyy-MM-dd HH:mm";
            _kickoffPicker.Value = match.Kickoff > DateTimePicker.MinimumDateTime
                ? match.Kickoff
                : DateTime.Now.AddHours(1);

            Button saveButton = new()
            {
                Location = new Point(190, 315),
                Size = new Size(95, 34),
                Text = "Gem"
            };
            saveButton.Click += saveButton_Click;

            Button cancelButton = new()
            {
                Location = new Point(295, 315),
                Size = new Size(95, 34),
                Text = "Annuller",
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void AddField(string labelText, Control control, int y, string? text)
        {
            Label label = new()
            {
                AutoSize = true,
                Location = new Point(20, y + 5),
                Text = labelText
            };
            control.Location = new Point(150, y);
            control.Size = new Size(240, 30);
            if (control is TextBox textBox && text != null)
            {
                textBox.Text = text;
            }
            Controls.Add(label);
            Controls.Add(control);
        }

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_team1IdTextBox.Text, out int team1Id) ||
                !int.TryParse(_team2IdTextBox.Text, out int team2Id) ||
                !decimal.TryParse(_odds1TextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal odds1) ||
                !decimal.TryParse(_oddsXTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal oddsX) ||
                !decimal.TryParse(_odds2TextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal odds2))
            {
                MessageBox.Show("Indtast gyldige tal.", "Ugyldige data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdatedMatch.Team1Id = team1Id;
            UpdatedMatch.Team2Id = team2Id;
            UpdatedMatch.Kickoff = _kickoffPicker.Value;
            UpdatedMatch.Odds1 = odds1;
            UpdatedMatch.OddsX = oddsX;
            UpdatedMatch.Odds2 = odds2;
            UpdatedMatch.FinalResult = _finalResultTextBox.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
