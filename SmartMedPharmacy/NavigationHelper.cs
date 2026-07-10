using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy
{
    internal static class NavigationHelper
    {
        public static void OpenForm(Form currentForm, Form nextForm)
        {
            nextForm.StartPosition = FormStartPosition.CenterScreen;
            nextForm.Show();
            currentForm.Hide();
        }

        public static void Logout(Form currentForm)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            OpenForm(currentForm, new frmLogin());
        }

        public static void ClearTextBoxes(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                    textBox.Clear();

                if (control.HasChildren)
                    ClearTextBoxes(control);
            }
        }
    }
}
