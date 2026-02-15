namespace lab10
{
    partial class Form1
    {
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

        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            listBox1 = new ListBox();
            textBox2 = new TextBox();
            listBox2 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(243, 27);
            textBox1.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 38);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(243, 304);
            listBox1.TabIndex = 0;
            listBox1.Click += focused_f;
            listBox1.DrawItem += listBox_DrawItem;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            listBox1.MouseDoubleClick += listBox1_MouseDoubleClick;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(364, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(245, 27);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // listBox2
            // 
            listBox2.DrawMode = DrawMode.OwnerDrawFixed;
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(364, 38);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(245, 304);
            listBox2.TabIndex = 0;
            listBox2.Click += focused_f;
            listBox2.DrawItem += listBox_DrawItem;
            listBox2.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            listBox2.MouseDoubleClick += listBox2_MouseDoubleClick;
            // 
            // button1
            // 
            button1.Location = new Point(285, 134);
            button1.Name = "button1";
            button1.Size = new Size(60, 60);
            button1.TabIndex = 2;
            button1.Text = ">>";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(285, 200);
            button2.Name = "button2";
            button2.Size = new Size(60, 60);
            button2.TabIndex = 3;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(149, 374);
            button3.Name = "button3";
            button3.Size = new Size(120, 60);
            button3.TabIndex = 4;
            button3.Text = "COPY";
            button3.UseVisualStyleBackColor = true;
            button3.Click += copy;
            // 
            // button4
            // 
            button4.Location = new Point(275, 374);
            button4.Name = "button4";
            button4.Size = new Size(120, 60);
            button4.TabIndex = 5;
            button4.Text = "DELETE";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(401, 374);
            button5.Name = "button5";
            button5.Size = new Size(120, 60);
            button5.TabIndex = 6;
            button5.Text = "NEW";
            button5.UseVisualStyleBackColor = true;
            button5.Click += buttonNew_Click;
            // 
            // button6
            // 
            button6.Location = new Point(261, 8);
            button6.Name = "button6";
            button6.Size = new Size(40, 34);
            button6.TabIndex = 7;
            button6.Text = "GO";
            button6.UseVisualStyleBackColor = true;
            button6.Click += buttonGoLeft_Click;
            // 
            // button7
            // 
            button7.Location = new Point(615, 5);
            button7.Name = "button7";
            button7.Size = new Size(39, 34);
            button7.TabIndex = 8;
            button7.Text = "GO";
            button7.UseVisualStyleBackColor = true;
            button7.Click += buttonGoRight_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 446);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox2);
            Controls.Add(textBox2);
            Controls.Add(listBox1);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Location = new Point(12, 38);
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Two Pane File Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private ListBox listBox1;
        private TextBox textBox2;
        private ListBox listBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
    }
}
