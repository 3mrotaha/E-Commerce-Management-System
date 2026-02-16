namespace UI
{
    partial class OrdersView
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
            productsReviewFlowPanel = new FlowLayoutPanel();
            ordersFlowPanel = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // productsReviewFlowPanel
            // 
            productsReviewFlowPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            productsReviewFlowPanel.AutoScroll = true;
            productsReviewFlowPanel.FlowDirection = FlowDirection.TopDown;
            productsReviewFlowPanel.Location = new Point(910, 79);
            productsReviewFlowPanel.Name = "productsReviewFlowPanel";
            productsReviewFlowPanel.Size = new Size(433, 894);
            productsReviewFlowPanel.TabIndex = 0;
            productsReviewFlowPanel.WrapContents = false;
            // 
            // ordersFlowPanel
            // 
            ordersFlowPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ordersFlowPanel.AutoScroll = true;
            ordersFlowPanel.BorderStyle = BorderStyle.FixedSingle;
            ordersFlowPanel.FlowDirection = FlowDirection.TopDown;
            ordersFlowPanel.Location = new Point(0, 79);
            ordersFlowPanel.Name = "ordersFlowPanel";
            ordersFlowPanel.Size = new Size(904, 894);
            ordersFlowPanel.TabIndex = 0;
            ordersFlowPanel.WrapContents = false;
            ordersFlowPanel.SizeChanged += ordersFlowPanel_SizeChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 44);
            label1.Name = "label1";
            label1.Size = new Size(148, 32);
            label1.TabIndex = 1;
            label1.Text = "Your orders";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(910, 44);
            label2.Name = "label2";
            label2.Size = new Size(339, 32);
            label2.TabIndex = 2;
            label2.Text = "Review Items you purchased";
            // 
            // OrdersView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(productsReviewFlowPanel);
            Controls.Add(ordersFlowPanel);
            Name = "OrdersView";
            Size = new Size(1343, 979);
            Load += OrdersView_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel productsReviewFlowPanel;
        private FlowLayoutPanel ordersFlowPanel;
        private Label label1;
        private Label label2;
    }
}
