namespace ClickClick47
{
    partial class ClickClick47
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClickClick47));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button1 = new Button();
            CpsInput = new NumericUpDown();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CpsInput).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(33, 26, 50);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-2, -4);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 71);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(204, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(14, 22);
            label1.Name = "label1";
            label1.Size = new Size(203, 38);
            label1.TabIndex = 0;
            label1.Text = "ClickClick47";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(139, 92, 246);
            button1.FlatAppearance.BorderColor = Color.FromArgb(167, 139, 250);
            button1.FlatAppearance.BorderSize = 4;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.FromArgb(184, 174, 207);
            button1.Location = new Point(82, 156);
            button1.Name = "button1";
            button1.Size = new Size(168, 54);
            button1.TabIndex = 1;
            button1.Text = "START f7";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // CpsInput
            // 
            CpsInput.BackColor = Color.FromArgb(139, 92, 246);
            CpsInput.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CpsInput.ForeColor = Color.FromArgb(184, 174, 207);
            CpsInput.Location = new Point(95, 112);
            CpsInput.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            CpsInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            CpsInput.Name = "CpsInput";
            CpsInput.Size = new Size(120, 24);
            CpsInput.TabIndex = 2;
            CpsInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
            CpsInput.ValueChanged += CpsInput_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(221, 115);
            label2.Name = "label2";
            label2.Size = new Size(35, 17);
            label2.TabIndex = 3;
            label2.Text = "CPS";
            // 
            // ClickClick47
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 11, 20);
            ClientSize = new Size(344, 243);
            Controls.Add(label2);
            Controls.Add(CpsInput);
            Controls.Add(button1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ClickClick47";
            Text = "ClickClick47";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)CpsInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label1;
        private PictureBox pictureBox1;
        private NumericUpDown CpsInput;
        private Label label2;
    }
}
