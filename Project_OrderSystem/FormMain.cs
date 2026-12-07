using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_OrderSystem
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void btnToFormMenu_Click(object sender, EventArgs e)
        {
            //引導至菜單
            FormMenu formMenu = new FormMenu();
            formMenu.ShowDialog();
        }

        private void btnToFormPOS_Click(object sender, EventArgs e)
        {
            //引導至POS端
            FormPOS formPOS = new FormPOS();
            formPOS.ShowDialog();
        }
    }
}
