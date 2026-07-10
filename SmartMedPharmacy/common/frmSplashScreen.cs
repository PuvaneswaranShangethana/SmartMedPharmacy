using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartMedPharmacy
{
    public partial class frmSplashScreen : Form
    {
        public frmSplashScreen()
        {
            InitializeComponent();
        }

        private void frmSplashScreen_Load(object sender, EventArgs e)
        {
            progressBarSplash.Value = 0;
            timerSplash.Start();
        }

        private void timerSplash_Tick(object sender, EventArgs e)
        {
            progressBarSplash.Value = Math.Min(progressBarSplash.Value + 2, 100);

            if (progressBarSplash.Value < 100) return;

            timerSplash.Stop();

            new frmLogin().Show();
            Hide();
        }
    }
}
