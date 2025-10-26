using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4._1
{
    public partial class Form1 : Form
    {
        Button btnChangeColor;
        TextBox txtInput;

        public Form1()
        {
            this.Text = "Первое приложение";

            txtInput = new TextBox { Top = 10, Left = 10, Width = 200 };
            btnChangeColor = new Button { Text = "Изменить цвет фона", Top = 40, Left = 10 };
            btnChangeColor.Click += (s, e) => this.BackColor = System.Drawing.Color.AliceBlue;

            Controls.Add(txtInput);
            Controls.Add(btnChangeColor);
        }

        [STAThread]
        static void Main()
        {
            Application.Run(new Form1());
        }
    }
}
