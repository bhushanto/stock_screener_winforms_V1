namespace stockStock
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            button1 = new Button();
            panel1 = new Panel();
            btnToggleView = new Button();
            panel2 = new Panel();
            btnPrint = new Button();
            checkedListBox1 = new CheckedListBox();
            lblStockName = new Label();
            btnPrevious = new Button();
            btnNext = new Button();
            btnSelect = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            panel3 = new Panel();
            dataGridView4 = new DataGridView();
            label5 = new Label();
            dataGridView3 = new DataGridView();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dataGridView2 = new DataGridView();
            lblstockInfo = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(151, 29);
            button1.TabIndex = 0;
            button1.Text = "Read ATH Excel(R)";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btn_Read_ATH_Excel;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(btnToggleView);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1902, 52);
            panel1.TabIndex = 1;
            // 
            // btnToggleView
            // 
            btnToggleView.Location = new Point(326, 12);
            btnToggleView.Name = "btnToggleView";
            btnToggleView.Size = new Size(164, 29);
            btnToggleView.TabIndex = 20;
            btnToggleView.Text = "View Standalone(V)";
            btnToggleView.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gray;
            panel2.Controls.Add(btnPrint);
            panel2.Controls.Add(checkedListBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 52);
            panel2.Name = "panel2";
            panel2.Size = new Size(305, 981);
            panel2.TabIndex = 2;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(139, 889);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(153, 35);
            btnPrint.TabIndex = 11;
            btnPrint.Text = "PRINT(P)";
            btnPrint.UseVisualStyleBackColor = true;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 18);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(280, 862);
            checkedListBox1.TabIndex = 3;
            // 
            // lblStockName
            // 
            lblStockName.AutoSize = true;
            lblStockName.BackColor = SystemColors.ControlText;
            lblStockName.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockName.ForeColor = Color.White;
            lblStockName.Location = new Point(326, 59);
            lblStockName.Name = "lblStockName";
            lblStockName.Size = new Size(159, 37);
            lblStockName.TabIndex = 4;
            lblStockName.Text = "stock name";
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(311, 941);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(130, 35);
            btnPrevious.TabIndex = 8;
            btnPrevious.Text = "PREV(A)";
            btnPrevious.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(1767, 941);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(130, 35);
            btnNext.TabIndex = 9;
            btnNext.Text = "NEXT(D)";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(1036, 941);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(139, 35);
            btnSelect.TabIndex = 10;
            btnSelect.Text = "SELECT(Q)";
            btnSelect.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ControlLight;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 55;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(100, 100, 180);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(15, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 25;
            dataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridView1.RowTemplate.DividerHeight = 1;
            dataGridView1.RowTemplate.Height = 55;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1537, 990);
            dataGridView1.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(15, 10);
            label1.Name = "label1";
            label1.Size = new Size(198, 31);
            label1.TabIndex = 12;
            label1.Text = "Quarterly Results";
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.BackColor = Color.DimGray;
            panel3.Controls.Add(dataGridView4);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(dataGridView3);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dataGridView2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(311, 99);
            panel3.Name = "panel3";
            panel3.Size = new Size(1586, 836);
            panel3.TabIndex = 14;
            // 
            // dataGridView4
            // 
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.AllowUserToDeleteRows = false;
            dataGridView4.AllowUserToOrderColumns = true;
            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView4.BackgroundColor = SystemColors.ControlLight;
            dataGridView4.BorderStyle = BorderStyle.None;
            dataGridView4.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView4.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView4.ColumnHeadersHeight = 55;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(100, 100, 180);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dataGridView4.DefaultCellStyle = dataGridViewCellStyle5;
            dataGridView4.EnableHeadersVisualStyles = false;
            dataGridView4.Location = new Point(15, 2685);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView4.RowHeadersVisible = false;
            dataGridView4.RowHeadersWidth = 25;
            dataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridView4.RowTemplate.DividerHeight = 1;
            dataGridView4.RowTemplate.Height = 55;
            dataGridView4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView4.Size = new Size(1537, 440);
            dataGridView4.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(15, 2651);
            label5.Name = "label5";
            label5.Size = new Size(242, 31);
            label5.TabIndex = 18;
            label5.Text = "Shareholding Pattern";
            // 
            // dataGridView3
            // 
            dataGridView3.AllowUserToAddRows = false;
            dataGridView3.AllowUserToDeleteRows = false;
            dataGridView3.AllowUserToOrderColumns = true;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.BackgroundColor = SystemColors.ControlLight;
            dataGridView3.BorderStyle = BorderStyle.None;
            dataGridView3.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView3.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridView3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridView3.ColumnHeadersHeight = 55;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Window;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(100, 100, 180);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dataGridView3.DefaultCellStyle = dataGridViewCellStyle7;
            dataGridView3.EnableHeadersVisualStyles = false;
            dataGridView3.Location = new Point(15, 1988);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView3.RowHeadersVisible = false;
            dataGridView3.RowHeadersWidth = 25;
            dataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridView3.RowTemplate.DividerHeight = 1;
            dataGridView3.RowTemplate.Height = 55;
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.Size = new Size(1537, 660);
            dataGridView3.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(15, 1954);
            label4.Name = "label4";
            label4.Size = new Size(163, 31);
            label4.TabIndex = 16;
            label4.Text = "Balance Sheet";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Bottom;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(0, 3125);
            label3.Name = "label3";
            label3.Size = new Size(300, 46);
            label3.TabIndex = 15;
            label3.Text = "********************";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(15, 1037);
            label2.Name = "label2";
            label2.Size = new Size(132, 31);
            label2.TabIndex = 14;
            label2.Text = "Profit_Loss";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AllowUserToOrderColumns = true;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.BackgroundColor = SystemColors.ControlLight;
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridView2.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(113, 96, 232);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridView2.ColumnHeadersHeight = 55;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Window;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(235, 230, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(100, 100, 180);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dataGridView2.DefaultCellStyle = dataGridViewCellStyle9;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.Location = new Point(15, 1071);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowHeadersWidth = 25;
            dataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridView2.RowTemplate.DividerHeight = 1;
            dataGridView2.RowTemplate.Height = 55;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(1537, 880);
            dataGridView2.TabIndex = 13;
            // 
            // lblstockInfo
            // 
            lblstockInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblstockInfo.AutoSize = true;
            lblstockInfo.BackColor = SystemColors.ControlText;
            lblstockInfo.Font = new Font("Calibri", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblstockInfo.ForeColor = Color.White;
            lblstockInfo.Location = new Point(1771, 59);
            lblstockInfo.Name = "lblstockInfo";
            lblstockInfo.Size = new Size(92, 24);
            lblstockInfo.TabIndex = 15;
            lblstockInfo.Text = "stock Info";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(1902, 1033);
            Controls.Add(lblstockInfo);
            Controls.Add(panel3);
            Controls.Add(btnSelect);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(lblStockName);
            Controls.Add(panel2);
            Controls.Add(panel1);
            KeyPreview = true;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private Panel panel2;
        private CheckedListBox checkedListBox1;
        private Label lblStockName;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnSelect;
        private Button btnPrint;
        private DataGridView dataGridView1;
        private Label label1;
        private Panel panel3;
        private Label label2;
        private DataGridView dataGridView2;
        private Label label3;
        private DataGridView dataGridView3;
        private Label label4;
        private Label label5;
        private DataGridView dataGridView4;
        private Label lblstockInfo;
        private Button btnToggleView;
    }
}
