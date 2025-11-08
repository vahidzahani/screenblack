using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace screenblack
{
    public partial class Form2 : Form
    {
        private Point lastMousePos;

        public Form2()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Point currentMousePos = Cursor.Position;

            // اگر موس حرکت کرده باشد
            if (currentMousePos != lastMousePos)
            {
                // X موس = Left فرم
                this.Left = currentMousePos.X;

                // فرم از بالای صفحه شروع شود
                this.Top = 0;

                // ارتفاع فرم برابر ارتفاع صفحه باشد
                this.Height = Screen.PrimaryScreen.WorkingArea.Height;

                // عرض فرم تا انتهای صفحه باشد
                this.Width = Screen.PrimaryScreen.WorkingArea.Width ;

                lastMousePos = currentMousePos; // به‌روزرسانی موقعیت موس
            }
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            lastMousePos = Cursor.Position; // ذخیره موقعیت اولیه موس
            this.TopMost = true;

        }
    }
}
