namespace TestDemo2.Tempates
{
    partial class CardTemplates
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            CardPic = new PictureBox();
            Discount = new Label();
            Category = new Label();
            Description = new Label();
            Creator = new Label();
            Dealer = new Label();
            Price = new Label();
            Unit = new Label();
            Count = new Label();
            NameInfo = new Label();
            StartPrice = new Label();
            EndPrice = new Label();
            ((System.ComponentModel.ISupportInitialize)CardPic).BeginInit();
            SuspendLayout();
            // 
            // CardPic
            // 
            CardPic.BorderStyle = BorderStyle.FixedSingle;
            CardPic.Location = new Point(4, 4);
            CardPic.Margin = new Padding(4);
            CardPic.Name = "CardPic";
            CardPic.Size = new Size(163, 236);
            CardPic.SizeMode = PictureBoxSizeMode.Zoom;
            CardPic.TabIndex = 0;
            CardPic.TabStop = false;
            // 
            // Discount
            // 
            Discount.BorderStyle = BorderStyle.FixedSingle;
            Discount.Location = new Point(576, 4);
            Discount.Name = "Discount";
            Discount.Size = new Size(128, 236);
            Discount.TabIndex = 0;
            Discount.Text = "Действующая скидка:";
            Discount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Category
            // 
            Category.ImageAlign = ContentAlignment.TopLeft;
            Category.Location = new Point(175, 4);
            Category.Margin = new Padding(4, 0, 4, 0);
            Category.Name = "Category";
            Category.Size = new Size(177, 43);
            Category.TabIndex = 2;
            Category.Text = "Категория: ";
            // 
            // Description
            // 
            Description.Location = new Point(175, 59);
            Description.Name = "Description";
            Description.Size = new Size(391, 76);
            Description.TabIndex = 3;
            Description.Text = "Описание товара: ";
            // 
            // Creator
            // 
            Creator.AutoSize = true;
            Creator.Location = new Point(174, 125);
            Creator.Name = "Creator";
            Creator.Size = new Size(142, 21);
            Creator.TabIndex = 4;
            Creator.Text = "Производитель: ";
            // 
            // Dealer
            // 
            Dealer.AutoSize = true;
            Dealer.Location = new Point(174, 146);
            Dealer.Name = "Dealer";
            Dealer.Size = new Size(109, 21);
            Dealer.TabIndex = 5;
            Dealer.Text = "Поставщик: ";
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Location = new Point(182, 177);
            Price.Name = "Price";
            Price.Size = new Size(58, 21);
            Price.TabIndex = 6;
            Price.Text = "Цена: ";
            // 
            // Unit
            // 
            Unit.AutoSize = true;
            Unit.Location = new Point(174, 198);
            Unit.Name = "Unit";
            Unit.Size = new Size(178, 21);
            Unit.TabIndex = 7;
            Unit.Text = "Единица измерения: ";
            // 
            // Count
            // 
            Count.AutoSize = true;
            Count.Location = new Point(174, 219);
            Count.Name = "Count";
            Count.Size = new Size(195, 21);
            Count.TabIndex = 8;
            Count.Text = "Количество на складе: ";
            // 
            // NameInfo
            // 
            NameInfo.Location = new Point(378, 4);
            NameInfo.Name = "NameInfo";
            NameInfo.Size = new Size(188, 43);
            NameInfo.TabIndex = 9;
            NameInfo.Text = "Наименование: ";
            // 
            // StartPrice
            // 
            StartPrice.AutoSize = true;
            StartPrice.Location = new Point(243, 177);
            StartPrice.Margin = new Padding(0);
            StartPrice.Name = "StartPrice";
            StartPrice.Size = new Size(53, 21);
            StartPrice.TabIndex = 7;
            StartPrice.Text = "label1";
            // 
            // EndPrice
            // 
            EndPrice.AutoSize = true;
            EndPrice.Location = new Point(299, 177);
            EndPrice.Name = "EndPrice";
            EndPrice.Size = new Size(53, 21);
            EndPrice.TabIndex = 8;
            EndPrice.Text = "label1";
            EndPrice.Click += EndPrice_Click;
            // 
            // CardTemplates
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Price);
            Controls.Add(StartPrice);
            Controls.Add(Discount);
            Controls.Add(EndPrice);
            Controls.Add(NameInfo);
            Controls.Add(Count);
            Controls.Add(Unit);
            Controls.Add(Dealer);
            Controls.Add(Creator);
            Controls.Add(Description);
            Controls.Add(Category);
            Controls.Add(CardPic);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "CardTemplates";
            Size = new Size(707, 245);
            Load += CardTemplates_Load;
            ((System.ComponentModel.ISupportInitialize)CardPic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox CardPic;
        private Label Category;
        private Label Description;
        private Label Creator;
        private Label Dealer;
        private Label Price;
        private Label Unit;
        private Label Count;
        private Label NameInfo;
        private Label Discount;
        private Label StartPrice;
        private Label EndPrice;
    }
}
