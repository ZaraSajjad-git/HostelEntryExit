using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Controls;
namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class EntryExitForm : Form
    {
        public EntryExitForm()
        {
            this.Text = "Entry Exit System";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl = new Label();
            lbl.Text = "Entry / Exit Form Coming Soon";
            lbl.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(200, 200);

            this.Controls.Add(lbl);
        }
    }
}