namespace TestDemo2
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            BackBtn = new Button();
            Greeter = new Label();
            CardPanel = new FlowLayoutPanel();
            UsePanel = new FlowLayoutPanel();
            FindLabel = new Label();
            FindBox = new TextBox();
            menuStrip1 = new MenuStrip();
            Sort = new ToolStripMenuItem();
            возростаниюToolStripMenuItem = new ToolStripMenuItem();
            убываниюToolStripMenuItem = new ToolStripMenuItem();
            Filter = new ToolStripMenuItem();
            всеПоставщикиToolStripMenuItem = new ToolStripMenuItem();
            обувьДляВасToolStripMenuItem = new ToolStripMenuItem();
            kariToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1.SuspendLayout();
            UsePanel.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.310586F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.689415F));
            tableLayoutPanel1.Controls.Add(BackBtn, 0, 0);
            tableLayoutPanel1.Controls.Add(Greeter, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1143, 50);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // BackBtn
            // 
            BackBtn.Dock = DockStyle.Fill;
            BackBtn.Location = new Point(3, 3);
            BackBtn.Name = "BackBtn";
            BackBtn.Size = new Size(169, 44);
            BackBtn.TabIndex = 0;
            BackBtn.Text = "Назад";
            BackBtn.UseVisualStyleBackColor = true;
            BackBtn.Click += BackBtn_Click;
            // 
            // Greeter
            // 
            Greeter.AutoSize = true;
            Greeter.Dock = DockStyle.Fill;
            Greeter.Location = new Point(178, 0);
            Greeter.Name = "Greeter";
            Greeter.Size = new Size(962, 50);
            Greeter.TabIndex = 1;
            Greeter.Text = "Вы авторизировались как: ";
            Greeter.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CardPanel
            // 
            CardPanel.AutoScroll = true;
            CardPanel.Dock = DockStyle.Fill;
            CardPanel.Location = new Point(0, 50);
            CardPanel.Name = "CardPanel";
            CardPanel.Size = new Size(1143, 580);
            CardPanel.TabIndex = 1;
            // 
            // UsePanel
            // 
            UsePanel.Controls.Add(FindLabel);
            UsePanel.Controls.Add(FindBox);
            UsePanel.Controls.Add(menuStrip1);
            UsePanel.Dock = DockStyle.Top;
            UsePanel.Location = new Point(0, 50);
            UsePanel.Name = "UsePanel";
            UsePanel.Size = new Size(1143, 37);
            UsePanel.TabIndex = 2;
            // 
            // FindLabel
            // 
            FindLabel.Location = new Point(3, 0);
            FindLabel.Name = "FindLabel";
            FindLabel.Size = new Size(71, 32);
            FindLabel.TabIndex = 0;
            FindLabel.Text = "Поиск";
            FindLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FindBox
            // 
            FindBox.BorderStyle = BorderStyle.FixedSingle;
            FindBox.Location = new Point(80, 3);
            FindBox.Name = "FindBox";
            FindBox.Size = new Size(150, 29);
            FindBox.TabIndex = 1;
            FindBox.TextChanged += FindBox_TextChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { Sort, Filter });
            menuStrip1.Location = new Point(233, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(351, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // Sort
            // 
            Sort.DropDownItems.AddRange(new ToolStripItem[] { возростаниюToolStripMenuItem, убываниюToolStripMenuItem });
            Sort.Name = "Sort";
            Sort.Size = new Size(113, 20);
            Sort.Text = "Сортировать по: ";
            // 
            // возростаниюToolStripMenuItem
            // 
            возростаниюToolStripMenuItem.Name = "возростаниюToolStripMenuItem";
            возростаниюToolStripMenuItem.Size = new Size(148, 22);
            возростаниюToolStripMenuItem.Text = "Возростанию";
            возростаниюToolStripMenuItem.Click += возростаниюToolStripMenuItem_Click;
            // 
            // убываниюToolStripMenuItem
            // 
            убываниюToolStripMenuItem.Name = "убываниюToolStripMenuItem";
            убываниюToolStripMenuItem.Size = new Size(148, 22);
            убываниюToolStripMenuItem.Text = "Убыванию";
            убываниюToolStripMenuItem.Click += убываниюToolStripMenuItem_Click;
            // 
            // Filter
            // 
            Filter.DropDownItems.AddRange(new ToolStripItem[] { всеПоставщикиToolStripMenuItem, обувьДляВасToolStripMenuItem, kariToolStripMenuItem });
            Filter.Name = "Filter";
            Filter.Size = new Size(110, 20);
            Filter.Text = "Фильтровать по:";
            // 
            // всеПоставщикиToolStripMenuItem
            // 
            всеПоставщикиToolStripMenuItem.Name = "всеПоставщикиToolStripMenuItem";
            всеПоставщикиToolStripMenuItem.Size = new Size(180, 22);
            всеПоставщикиToolStripMenuItem.Text = "Все поставщики";
            всеПоставщикиToolStripMenuItem.Click += всеПоставщикиToolStripMenuItem_Click;
            // 
            // обувьДляВасToolStripMenuItem
            // 
            обувьДляВасToolStripMenuItem.Name = "обувьДляВасToolStripMenuItem";
            обувьДляВасToolStripMenuItem.Size = new Size(180, 22);
            обувьДляВасToolStripMenuItem.Text = "Обувь для вас";
            обувьДляВасToolStripMenuItem.Click += обувьДляВасToolStripMenuItem_Click;
            // 
            // kariToolStripMenuItem
            // 
            kariToolStripMenuItem.Name = "kariToolStripMenuItem";
            kariToolStripMenuItem.Size = new Size(180, 22);
            kariToolStripMenuItem.Text = "Kari";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 630);
            Controls.Add(UsePanel);
            Controls.Add(CardPanel);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            UsePanel.ResumeLayout(false);
            UsePanel.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button BackBtn;
        private Label Greeter;
        private FlowLayoutPanel CardPanel;
        private FlowLayoutPanel UsePanel;
        private Label FindLabel;
        private TextBox FindBox;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem Sort;
        private ToolStripMenuItem возростаниюToolStripMenuItem;
        private ToolStripMenuItem убываниюToolStripMenuItem;
        private ToolStripMenuItem Filter;
        private ToolStripMenuItem обувьДляВасToolStripMenuItem;
        private ToolStripMenuItem kariToolStripMenuItem;
        private ToolStripMenuItem всеПоставщикиToolStripMenuItem;
    }
}