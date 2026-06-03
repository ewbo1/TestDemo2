using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TestDemo2.ModalForm
{
    public partial class ModalProduct : Form
    {
        public ModalProduct()
        {
            InitializeComponent();
        }

        private void ModalProduct_Load(object sender, EventArgs e)
        {

        }

        private void ModalProduct_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(this.Owner is MainForm mainForm)
            {
                mainForm.UpdateList();
            }
        }
    }
}
