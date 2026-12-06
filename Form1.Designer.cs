namespace IntegralLab5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miCalc = new System.Windows.Forms.ToolStripMenuItem();
            this.miCalculate = new System.Windows.Forms.ToolStripMenuItem();
            this.miClear = new System.Windows.Forms.ToolStripMenuItem();
            this.miData = new System.Windows.Forms.ToolStripMenuItem();
            this.miRandom = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.grpMethods = new System.Windows.Forms.GroupBox();
            this.chkSimpson = new System.Windows.Forms.CheckBox();
            this.chkTrapezoid = new System.Windows.Forms.CheckBox();
            this.chkRectangle = new System.Windows.Forms.CheckBox();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblSyntax = new System.Windows.Forms.Label();
            this.txtEps = new System.Windows.Forms.TextBox();
            this.lblEps = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblA = new System.Windows.Forms.Label();
            this.txtFunction = new System.Windows.Forms.TextBox();
            this.lblFunction = new System.Windows.Forms.Label();
            this.panelGraph = new System.Windows.Forms.Panel();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.colMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOptimal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.grpMethods.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miCalc,
            this.miData,
            this.miHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1180, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // miFile
            // 
            this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miExit});
            this.miFile.Name = "miFile";
            this.miFile.Size = new System.Drawing.Size(59, 24);
            this.miFile.Text = "Файл";
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(136, 26);
            this.miExit.Text = "Выход";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // miCalc
            // 
            this.miCalc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCalculate,
            this.miClear});
            this.miCalc.Name = "miCalc";
            this.miCalc.Size = new System.Drawing.Size(71, 24);
            this.miCalc.Text = "Расчёт";
            // 
            // miCalculate
            // 
            this.miCalculate.Name = "miCalculate";
            this.miCalculate.Size = new System.Drawing.Size(166, 26);
            this.miCalculate.Text = "Вычислить";
            this.miCalculate.Click += new System.EventHandler(this.miCalculate_Click);
            // 
            // miClear
            // 
            this.miClear.Name = "miClear";
            this.miClear.Size = new System.Drawing.Size(166, 26);
            this.miClear.Text = "Очистить";
            this.miClear.Click += new System.EventHandler(this.miClear_Click);
            // 
            // miData
            // 
            this.miData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miRandom});
            this.miData.Name = "miData";
            this.miData.Size = new System.Drawing.Size(78, 24);
            this.miData.Text = "Данные";
            // 
            // miRandom
            // 
            this.miRandom.Name = "miRandom";
            this.miRandom.Size = new System.Drawing.Size(297, 26);
            this.miRandom.Text = "Сгенерировать случайные данные";
            this.miRandom.Click += new System.EventHandler(this.miRandom_Click);
            // 
            // miHelp
            // 
            this.miHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miAbout});
            this.miHelp.Name = "miHelp";
            this.miHelp.Size = new System.Drawing.Size(81, 24);
            this.miHelp.Text = "Справка";
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            this.miAbout.Size = new System.Drawing.Size(187, 26);
            this.miAbout.Text = "О программе";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // panelInput
            // 
            this.panelInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelInput.Controls.Add(this.lblHint);
            this.panelInput.Controls.Add(this.grpMethods);
            this.panelInput.Controls.Add(this.grpInput);
            this.panelInput.Location = new System.Drawing.Point(12, 30);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(340, 678);
            this.panelInput.TabIndex = 1;
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(0, 398);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(340, 90);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "1. Введите функцию и пределы.\r\n2. Отметьте методы.\r\n3. «Расчёт → Вычислить».\r\n\r\nСтрока таблицы показывает своё разбиение на графике.";
            // 
            // grpMethods
            // 
            this.grpMethods.Controls.Add(this.chkSimpson);
            this.grpMethods.Controls.Add(this.chkTrapezoid);
            this.grpMethods.Controls.Add(this.chkRectangle);
            this.grpMethods.Location = new System.Drawing.Point(0, 258);
            this.grpMethods.Name = "grpMethods";
            this.grpMethods.Size = new System.Drawing.Size(340, 130);
            this.grpMethods.TabIndex = 1;
            this.grpMethods.TabStop = false;
            this.grpMethods.Text = "Методы (можно несколько)";
            // 
            // chkSimpson
            // 
            this.chkSimpson.AutoSize = true;
            this.chkSimpson.Checked = true;
            this.chkSimpson.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSimpson.Location = new System.Drawing.Point(12, 85);
            this.chkSimpson.Name = "chkSimpson";
            this.chkSimpson.Size = new System.Drawing.Size(208, 20);
            this.chkSimpson.TabIndex = 2;
            this.chkSimpson.Text = "Метод парабол (Симпсона)";
            this.chkSimpson.UseVisualStyleBackColor = true;
            // 
            // chkTrapezoid
            // 
            this.chkTrapezoid.AutoSize = true;
            this.chkTrapezoid.Checked = true;
            this.chkTrapezoid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTrapezoid.Location = new System.Drawing.Point(12, 55);
            this.chkTrapezoid.Name = "chkTrapezoid";
            this.chkTrapezoid.Size = new System.Drawing.Size(137, 20);
            this.chkTrapezoid.TabIndex = 1;
            this.chkTrapezoid.Text = "Метод трапеций";
            this.chkTrapezoid.UseVisualStyleBackColor = true;
            // 
            // chkRectangle
            // 
            this.chkRectangle.AutoSize = true;
            this.chkRectangle.Checked = true;
            this.chkRectangle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRectangle.Location = new System.Drawing.Point(12, 25);
            this.chkRectangle.Name = "chkRectangle";
            this.chkRectangle.Size = new System.Drawing.Size(196, 20);
            this.chkRectangle.TabIndex = 0;
            this.chkRectangle.Text = "Метод прямоугольников";
            this.chkRectangle.UseVisualStyleBackColor = true;
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblSyntax);
            this.grpInput.Controls.Add(this.txtEps);
            this.grpInput.Controls.Add(this.lblEps);
            this.grpInput.Controls.Add(this.txtB);
            this.grpInput.Controls.Add(this.lblB);
            this.grpInput.Controls.Add(this.txtA);
            this.grpInput.Controls.Add(this.lblA);
            this.grpInput.Controls.Add(this.txtFunction);
            this.grpInput.Controls.Add(this.lblFunction);
            this.grpInput.Location = new System.Drawing.Point(0, 0);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(340, 250);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Исходные данные";
            // 
            // lblSyntax
            // 
            this.lblSyntax.ForeColor = System.Drawing.Color.DimGray;
            this.lblSyntax.Location = new System.Drawing.Point(12, 130);
            this.lblSyntax.Name = "lblSyntax";
            this.lblSyntax.Size = new System.Drawing.Size(310, 55);
            this.lblSyntax.TabIndex = 8;
            this.lblSyntax.Text = "Поддерживаются: + - * / ^, sin, cos, tan, exp, ln, lg, sqrt, abs, pi, e. Пример: x*x";
            // 
            // txtEps
            // 
            this.txtEps.Location = new System.Drawing.Point(228, 98);
            this.txtEps.Name = "txtEps";
            this.txtEps.Size = new System.Drawing.Size(90, 22);
            this.txtEps.TabIndex = 7;
            this.txtEps.Text = "0.001";
            // 
            // lblEps
            // 
            this.lblEps.AutoSize = true;
            this.lblEps.Location = new System.Drawing.Point(228, 78);
            this.lblEps.Name = "lblEps";
            this.lblEps.Size = new System.Drawing.Size(84, 16);
            this.lblEps.TabIndex = 6;
            this.lblEps.Text = "Точность ε:";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(120, 98);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(90, 22);
            this.txtB.TabIndex = 5;
            this.txtB.Text = "1";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(120, 78);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(126, 16);
            this.lblB.TabIndex = 4;
            this.lblB.Text = "Верхний предел b:";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(12, 98);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(90, 22);
            this.txtA.TabIndex = 3;
            this.txtA.Text = "0";
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(12, 78);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(122, 16);
            this.lblA.TabIndex = 2;
            this.lblA.Text = "Нижний предел a:";
            // 
            // txtFunction
            // 
            this.txtFunction.Location = new System.Drawing.Point(12, 45);
            this.txtFunction.Name = "txtFunction";
            this.txtFunction.Size = new System.Drawing.Size(310, 22);
            this.txtFunction.TabIndex = 1;
            this.txtFunction.Text = "x*x";
            // 
            // lblFunction
            // 
            this.lblFunction.AutoSize = true;
            this.lblFunction.Location = new System.Drawing.Point(12, 25);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(94, 16);
            this.lblFunction.TabIndex = 0;
            this.lblFunction.Text = "Функция f(x):";
            // 
            // panelGraph
            // 
            this.panelGraph.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGraph.BackColor = System.Drawing.Color.White;
            this.panelGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGraph.Location = new System.Drawing.Point(360, 30);
            this.panelGraph.Name = "panelGraph";
            this.panelGraph.Size = new System.Drawing.Size(808, 420);
            this.panelGraph.TabIndex = 2;
            this.panelGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.panelGraph_Paint);
            this.panelGraph.Resize += new System.EventHandler(this.panelGraph_Resize);
            // 
            // gridResults
            // 
            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResults.BackgroundColor = System.Drawing.Color.White;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMethod,
            this.colN,
            this.colValue,
            this.colDiff,
            this.colOptimal});
            this.gridResults.Location = new System.Drawing.Point(360, 460);
            this.gridResults.MultiSelect = false;
            this.gridResults.Name = "gridResults";
            this.gridResults.ReadOnly = true;
            this.gridResults.RowHeadersVisible = false;
            this.gridResults.RowHeadersWidth = 51;
            this.gridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResults.Size = new System.Drawing.Size(808, 248);
            this.gridResults.TabIndex = 3;
            this.gridResults.SelectionChanged += new System.EventHandler(this.gridResults_SelectionChanged);
            // 
            // colMethod
            // 
            this.colMethod.FillWeight = 40F;
            this.colMethod.HeaderText = "Метод";
            this.colMethod.MinimumWidth = 6;
            this.colMethod.Name = "colMethod";
            this.colMethod.ReadOnly = true;
            // 
            // colN
            // 
            this.colN.FillWeight = 10F;
            this.colN.HeaderText = "n";
            this.colN.MinimumWidth = 6;
            this.colN.Name = "colN";
            this.colN.ReadOnly = true;
            // 
            // colValue
            // 
            this.colValue.FillWeight = 25F;
            this.colValue.HeaderText = "Значение интеграла";
            this.colValue.MinimumWidth = 6;
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            // 
            // colDiff
            // 
            this.colDiff.FillWeight = 15F;
            this.colDiff.HeaderText = "Δ";
            this.colDiff.MinimumWidth = 6;
            this.colDiff.Name = "colDiff";
            this.colDiff.ReadOnly = true;
            // 
            // colOptimal
            // 
            this.colOptimal.FillWeight = 15F;
            this.colOptimal.HeaderText = "Оптимальное";
            this.colOptimal.MinimumWidth = 6;
            this.colOptimal.Name = "colOptimal";
            this.colOptimal.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.panelGraph);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа №5 — Вычисление определённого интеграла";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.grpMethods.ResumeLayout(false);
            this.grpMethods.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miFile;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem miCalc;
        private System.Windows.Forms.ToolStripMenuItem miCalculate;
        private System.Windows.Forms.ToolStripMenuItem miClear;
        private System.Windows.Forms.ToolStripMenuItem miData;
        private System.Windows.Forms.ToolStripMenuItem miRandom;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.TextBox txtFunction;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label lblEps;
        private System.Windows.Forms.TextBox txtEps;
        private System.Windows.Forms.Label lblSyntax;
        private System.Windows.Forms.GroupBox grpMethods;
        private System.Windows.Forms.CheckBox chkRectangle;
        private System.Windows.Forms.CheckBox chkTrapezoid;
        private System.Windows.Forms.CheckBox chkSimpson;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel panelGraph;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiff;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOptimal;
    }
}
