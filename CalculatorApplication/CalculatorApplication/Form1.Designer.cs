namespace CalculatorApplication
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
            txtBoxInput1 = new TextBox();
            cbOperator = new ComboBox();
            label2 = new Label();
            txtBoxInput2 = new TextBox();
            label3 = new Label();
            lblDisplayTotal = new Label();
            label5 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(121, 17);
            label1.TabIndex = 0;
            label1.Text = "Enter First Number:";
            // 
            // txtBoxInput1
            // 
            txtBoxInput1.Location = new Point(198, 17);
            txtBoxInput1.Name = "txtBoxInput1";
            txtBoxInput1.Size = new Size(182, 25);
            txtBoxInput1.TabIndex = 1;
            // 
            // cbOperator
            // 
            cbOperator.FormattingEnabled = true;
            cbOperator.Location = new Point(198, 48);
            cbOperator.Name = "cbOperator";
            cbOperator.Size = new Size(61, 25);
            cbOperator.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 82);
            label2.Name = "label2";
            label2.Size = new Size(140, 17);
            label2.TabIndex = 3;
            label2.Text = "Enter Second Number:";
            // 
            // txtBoxInput2
            // 
            txtBoxInput2.Location = new Point(198, 79);
            txtBoxInput2.Name = "txtBoxInput2";
            txtBoxInput2.Size = new Size(182, 25);
            txtBoxInput2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 129);
            label3.Name = "label3";
            label3.Size = new Size(53, 17);
            label3.TabIndex = 5;
            label3.Text = "Answer:";
            // 
            // lblDisplayTotal
            // 
            lblDisplayTotal.AutoSize = true;
            lblDisplayTotal.Location = new Point(198, 129);
            lblDisplayTotal.Name = "lblDisplayTotal";
            lblDisplayTotal.Size = new Size(23, 17);
            lblDisplayTotal.TabIndex = 6;
            lblDisplayTotal.Text = "---";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(198, 156);
            label5.Name = "label5";
            label5.Size = new Size(183, 17);
            label5.TabIndex = 7;
            label5.Text = "─────────────────────────";
            // 
            // button1
            // 
            button1.Location = new Point(198, 189);
            button1.Name = "button1";
            button1.Size = new Size(182, 32);
            button1.TabIndex = 8;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 254);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(lblDisplayTotal);
            Controls.Add(label3);
            Controls.Add(txtBoxInput2);
            Controls.Add(label2);
            Controls.Add(cbOperator);
            Controls.Add(txtBoxInput1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtBoxInput1;
        private ComboBox cbOperator;
        private Label label2;
        private TextBox txtBoxInput2;
        private Label label3;
        private Label lblDisplayTotal;
        private Label label5;
        private Button button1;
    }
}
