namespace UI
{
    partial class StartupView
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
            panelMain = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            mainViewCategoriesList = new ListBox();
            mainViewLoginBtn = new Button();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.Controls.Add(flowLayoutPanel1);
            panelMain.Controls.Add(mainViewCategoriesList);
            panelMain.Controls.Add(mainViewLoginBtn);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1215, 933);
            panelMain.TabIndex = 1;
            panelMain.Paint += panelMain_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(12, 62);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(963, 849);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint_1;
            // 
            // mainViewCategoriesList
            // 
            mainViewCategoriesList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            mainViewCategoriesList.FormattingEnabled = true;
            mainViewCategoriesList.Location = new Point(981, 57);
            mainViewCategoriesList.Name = "mainViewCategoriesList";
            mainViewCategoriesList.Size = new Size(213, 854);
            mainViewCategoriesList.TabIndex = 1;
            mainViewCategoriesList.SelectedValueChanged += mainViewCategoriesList_SelectedValueChanged;
            // 
            // mainViewLoginBtn
            // 
            mainViewLoginBtn.Location = new Point(12, 12);
            mainViewLoginBtn.Name = "mainViewLoginBtn";
            mainViewLoginBtn.Size = new Size(112, 34);
            mainViewLoginBtn.TabIndex = 0;
            mainViewLoginBtn.Text = "Login";
            mainViewLoginBtn.UseVisualStyleBackColor = true;
            mainViewLoginBtn.Click += button1_Click;
            // 
            // StartupView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelMain);
            Name = "StartupView";
            Size = new Size(1215, 933);
            Load += StartupView_Load;
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private FlowLayoutPanel flowLayoutPanel1;
        private ListBox mainViewCategoriesList;
        private Button mainViewLoginBtn;
    }
}
