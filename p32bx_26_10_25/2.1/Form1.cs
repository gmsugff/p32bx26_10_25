using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2._1
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

        const uint WM_SETTEXT = 0x000C;

        TextBox txtNewTitle;
        Button btnChangeTitle;

        public Form1()
        {
            txtNewTitle = new TextBox { Top = 10, Left = 10, Width = 200 };
            btnChangeTitle = new Button { Text = "Изменить заголовок", Top = 40, Left = 10 };

            btnChangeTitle.Click += BtnChangeTitle_Click;

            Controls.Add(txtNewTitle);
            Controls.Add(btnChangeTitle);
        }

        private void BtnChangeTitle_Click(object sender, EventArgs e)
        {
            string targetWindowTitle = "Название окна"; 
            IntPtr hWnd = FindWindow(null, targetWindowTitle);
            if (hWnd != IntPtr.Zero)
            {
                string newTitle = txtNewTitle.Text;
                SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, newTitle);
            }
            else
            {
                MessageBox.Show("Окно не найдено");
            }
        }

        [STAThread]
        static void Main()
        {
            Application.Run(new Form1());
        }
    }
}
