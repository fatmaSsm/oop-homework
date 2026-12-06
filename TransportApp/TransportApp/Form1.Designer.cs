namespace TransportApp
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
            label1 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label4 = new Label();
            listBox1 = new ListBox();
            SuspendLayout();
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(60, 53);
            label1.Name = "label1";
            label1.Size = new Size(145, 32);
            label1.TabIndex = 0;
            label1.Text = "Vehicle Type";
            //
            // comboBox1
            //
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Select", "Bus", "Metro" });
            comboBox1.Location = new Point(240, 50);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(250, 40);
            comboBox1.TabIndex = 1;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(60, 118);
            label2.Name = "label2";
            label2.Size = new Size(107, 32);
            label2.TabIndex = 2;
            label2.Text = "Route No";
            //
            // textBox1
            //
            textBox1.Location = new Point(240, 115);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(250, 39);
            textBox1.TabIndex = 3;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(60, 183);
            label3.Name = "label3";
            label3.Size = new Size(102, 32);
            label3.TabIndex = 4;
            label3.Text = "Capacity";
            //
            // textBox2
            //
            textBox2.Location = new Point(240, 180);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(250, 39);
            textBox2.TabIndex = 5;
            //
            // button1
            //
            button1.Location = new Point(550, 46);
            button1.Name = "button1";
            button1.Size = new Size(210, 46);
            button1.TabIndex = 6;
            button1.Text = "Take Passenger";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            //
            // button2
            //
            button2.Location = new Point(550, 111);
            button2.Name = "button2";
            button2.Size = new Size(210, 46);
            button2.TabIndex = 7;
            button2.Text = "Collect Fare";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            //
            // button3
            //
            button3.Location = new Point(550, 176);
            button3.Name = "button3";
            button3.Size = new Size(210, 46);
            button3.TabIndex = 8;
            button3.Text = "Show Info";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Location = new Point(60, 250);
            label4.Name = "label4";
            label4.Size = new Size(84, 32);
            label4.TabIndex = 9;
            label4.Text = "Results";
            //
            // listBox1
            //
            listBox1.FormattingEnabled = true;
            listBox1.HorizontalScrollbar = true;
            listBox1.Location = new Point(60, 290);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1000, 196);
            listBox1.TabIndex = 10;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 530);
            Controls.Add(listBox1);
            Controls.Add(label4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Public Transport System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBox1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label4;
        private ListBox listBox1;
    }
}
