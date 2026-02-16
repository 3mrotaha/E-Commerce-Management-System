namespace UI
{
    partial class CreditCardView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreditCardView));
            panel1 = new Panel();
            cardNumberLbl = new Label();
            pictureBox1 = new PictureBox();
            selectionButton = new RadioButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(selectionButton);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(cardNumberLbl);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(604, 61);
            panel1.TabIndex = 0;
            // 
            // cardNumberLbl
            // 
            cardNumberLbl.AutoSize = true;
            cardNumberLbl.Location = new Point(119, 18);
            cardNumberLbl.Name = "cardNumberLbl";
            cardNumberLbl.Size = new Size(59, 25);
            cardNumberLbl.TabIndex = 0;
            cardNumberLbl.Text = "label1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(51, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 55);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // selectionButton
            // 
            selectionButton.AutoSize = true;
            selectionButton.Location = new Point(14, 20);
            selectionButton.Name = "selectionButton";
            selectionButton.Size = new Size(21, 20);
            selectionButton.TabIndex = 2;
            selectionButton.TabStop = true;
            selectionButton.UseVisualStyleBackColor = true;
            selectionButton.CheckedChanged += selectionButton_CheckedChanged;
            // 
            // CreditCardView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "CreditCardView";
            Size = new Size(604, 61);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label cardNumberLbl;
        private RadioButton selectionButton;
    }
}
