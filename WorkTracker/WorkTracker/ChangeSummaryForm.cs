using System;
using System.Drawing;
using System.Windows.Forms;

namespace WorkTracker;

internal sealed class ChangeSummaryForm : Form
{
    private readonly ProjectTableController _editMode;
    public ChangeSummaryForm(string text, bool allowExitChoices = false)
    {
        Text = "Зміни в таблиці";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(480, 340);

        var box = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Text = text.ReplaceLineEndings()
        };
        Controls.Add(box);

        if (!allowExitChoices)
        {
            var ok = new Button
            {
                Text = "ОК",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Bottom,
                Height = 34
            };
            Controls.Add(ok);
            AcceptButton = ok;
            return;
        }

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 42,
            Padding = new Padding(3)
        };
        var stay = new Button { Text = "Залишитися", DialogResult = DialogResult.Cancel, AutoSize = true };
        var discard = new Button { Text = "Відкинути незбережені зміни", DialogResult = DialogResult.No, AutoSize = true };
        var save = new Button { Text = "Зберегти", DialogResult = DialogResult.Yes, AutoSize = true };
        actions.Controls.Add(stay);
        actions.Controls.Add(discard);
        actions.Controls.Add(save);
        Controls.Add(actions);
        CancelButton = stay;
        AcceptButton = save;
    }
}
