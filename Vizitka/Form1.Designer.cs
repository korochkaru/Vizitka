namespace Vizitka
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
            groupBox1 = new GroupBox();
            textBoxCity = new TextBox();
            textBoxName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            buttonClear = new Button();
            buttonShow = new Button();
            groupBox2 = new GroupBox();
            checkBoxHide = new CheckBox();
            labelGreeting = new Label();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxCity);
            groupBox1.Controls.Add(textBoxName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(311, 127);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Личные данные";
            // 
            // textBoxCity
            // 
            textBoxCity.Location = new Point(6, 89);
            textBoxCity.Name = "textBoxCity";
            textBoxCity.PlaceholderText = "Например: Москва";
            textBoxCity.Size = new Size(299, 23);
            textBoxCity.TabIndex = 3;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(6, 41);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "Например: Петя";
            textBoxName.Size = new Size(299, 23);
            textBoxName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(6, 67);
            label2.Name = "label2";
            label2.Size = new Size(51, 19);
            label2.TabIndex = 0;
            label2.Text = "Город";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(38, 19);
            label1.TabIndex = 0;
            label1.Text = "Имя";
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonClear);
            panel1.Controls.Add(buttonShow);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 254);
            panel1.Name = "panel1";
            panel1.Size = new Size(335, 71);
            panel1.TabIndex = 0;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(183, 13);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(140, 46);
            buttonClear.TabIndex = 4;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonShow
            // 
            buttonShow.Location = new Point(12, 13);
            buttonShow.Name = "buttonShow";
            buttonShow.Size = new Size(140, 46);
            buttonShow.TabIndex = 3;
            buttonShow.Text = "Показать приветствие";
            buttonShow.UseVisualStyleBackColor = true;
            buttonShow.Click += buttonShow_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBoxHide);
            groupBox2.Controls.Add(labelGreeting);
            groupBox2.Location = new Point(12, 145);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(311, 100);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Результат";
            // 
            // checkBoxHide
            // 
            checkBoxHide.AutoSize = true;
            checkBoxHide.Location = new Point(238, 75);
            checkBoxHide.Name = "checkBoxHide";
            checkBoxHide.RightToLeft = RightToLeft.Yes;
            checkBoxHide.Size = new Size(67, 19);
            checkBoxHide.TabIndex = 0;
            checkBoxHide.TabStop = false;
            checkBoxHide.Text = "Скрыть";
            checkBoxHide.UseVisualStyleBackColor = true;
            checkBoxHide.CheckedChanged += checkBoxHide_CheckedChanged;
            // 
            // labelGreeting
            // 
            labelGreeting.AutoSize = true;
            labelGreeting.Font = new Font("Cambria", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelGreeting.ForeColor = Color.DarkGreen;
            labelGreeting.Location = new Point(6, 19);
            labelGreeting.MaximumSize = new Size(300, 75);
            labelGreeting.Name = "labelGreeting";
            labelGreeting.Size = new Size(0, 22);
            labelGreeting.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 325);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Электронная визитка";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private Button buttonClear;
        private Button buttonShow;
        private GroupBox groupBox2;
        private Label labelGreeting;
        public TextBox textBoxName;
        public TextBox textBoxCity;
        private CheckBox checkBoxHide;
    }
}
