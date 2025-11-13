using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class FormBrainrot : Form
    {
        private Timer timer;
        private float countdown = 5;
        public FormBrainrot()
        {
            InitializeComponent();
        }

        private void FormBrainrot_Load(object sender, EventArgs e)
        {

            axWindowsMediaPlayer1.URL = @"C:\Users\ASUS\OneDrive\Hình ảnh\vinformcuoiki\Download.mp4";
            axWindowsMediaPlayer1.Ctlcontrols.play();
            StartCountdown();

            this.FormClosing += FormBrainrot_FormClosing; 
        }
   

        private void FormBrainrot_FormClosing(object sender, FormClosingEventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.stop();
            axWindowsMediaPlayer1.close();
        }

        private void StartCountdown()
        {
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            countdown--;

            if (countdown <= 0)
            {
                timer.Stop();
                this.Close();
            }
        }


    }
}
