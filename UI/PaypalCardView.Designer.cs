namespace UI
{
    partial class PaypalCardView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaypalCardView));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            selectionButton = new RadioButton();
            paypalAccEmailLbl = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(56, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 55);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(selectionButton);
            panel1.Controls.Add(paypalAccEmailLbl);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(604, 61);
            panel1.TabIndex = 1;
            // 
            // selectionButton
            // 
            selectionButton.AutoSize = true;
            selectionButton.Location = new Point(16, 21);
            selectionButton.Name = "selectionButton";
            selectionButton.Size = new Size(21, 20);
            selectionButton.TabIndex = 2;
            selectionButton.TabStop = true;
            selectionButton.UseVisualStyleBackColor = true;
            selectionButton.CheckedChanged += selectionButton_CheckedChanged;
            // 
            // paypalAccEmailLbl
            // 
            paypalAccEmailLbl.AutoSize = true;
            paypalAccEmailLbl.Location = new Point(125, 19);
            paypalAccEmailLbl.Name = "paypalAccEmailLbl";
            paypalAccEmailLbl.Size = new Size(59, 25);
            paypalAccEmailLbl.TabIndex = 1;
            paypalAccEmailLbl.Text = "label1";
            // 
            // PaypalCardView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "PaypalCardView";
            Size = new Size(604, 61);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label paypalAccEmailLbl;
        private RadioButton selectionButton;
    }
}
