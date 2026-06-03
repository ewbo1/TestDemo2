using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TestDemo2.Tempates
{
    public partial class CardTemplates : UserControl
    {
        public CardTemplates()
        {
            InitializeComponent();
            RegClick(this);
        }

        private void CardTemplates_Load(object sender, EventArgs e)
        {

        }

        private void RegClick(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Click += ClickCard;
                if (c.HasChildren)
                    RegClick(c);
            }
        }

        private void ClickCard(object sender, EventArgs e)
        {
            this.OnClick(e);
        }

        public void SetData(string category, string name, string description, string creator, string dealer, double price, string unit, double count, double discount, Image image)
        {
            Category.Text += category;
            NameInfo.Text += name;
            Description.Text += description;
            Creator.Text += creator;
            Dealer.Text += dealer;
            StartPrice.ForeColor = Color.Red;
            StartPrice.Font = new Font(StartPrice.Font, StartPrice.Font.Style | FontStyle.Strikeout);
            StartPrice.Text = price.ToString();
            Unit.Text += unit;
            Count.Text += count.ToString();
            Discount.Text += $"\n{discount}%";
            CardPic.Image = image;

            if (count == 0)
                Count.BackColor = Color.FromName("GradientActiveCaption");

            EndPrice.Text = (price - (price / 100.0 * discount)).ToString();

        }

        private void EndPrice_Click(object sender, EventArgs e)
        {

        }
    }
}
