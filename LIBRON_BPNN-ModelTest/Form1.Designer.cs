namespace LIBRON_BPNN_ModelTest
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

        private void InitializeComponent()
        {
            this.btnInit = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtD = new System.Windows.Forms.TextBox();
            this.txtEpochs = new System.Windows.Forms.TextBox();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblEpochs = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // Initialize Button
            this.btnInit.Location = new System.Drawing.Point(20, 20);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(150, 30);
            this.btnInit.Text = "Create BPNN";
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);

            // Train Button
            this.btnTrain.Location = new System.Drawing.Point(20, 60);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(150, 30);
            this.btnTrain.Text = "Train";
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);

            // Label for Epochs
            this.lblEpochs.Location = new System.Drawing.Point(200, 40);
            this.lblEpochs.Name = "lblEpochs";
            this.lblEpochs.Size = new System.Drawing.Size(100, 20);
            this.lblEpochs.Text = "Epochs:";

            // Epochs TextBox
            this.txtEpochs.Location = new System.Drawing.Point(200, 60);
            this.txtEpochs.Name = "txtEpochs";
            this.txtEpochs.Size = new System.Drawing.Size(100, 23);
            this.txtEpochs.Text = "500";

            // Test Button
            this.btnTest.Location = new System.Drawing.Point(20, 260);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(150, 30);
            this.btnTest.Text = "Test Input";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);

            // Input A
            this.txtA.Location = new System.Drawing.Point(20, 120);
            this.txtA.Name = "txtA";
            this.txtA.PlaceholderText = "Input A (0/1)";

            // Input B
            this.txtB.Location = new System.Drawing.Point(20, 150);
            this.txtB.Name = "txtB";
            this.txtB.PlaceholderText = "Input B (0/1)";

            // Input C
            this.txtC.Location = new System.Drawing.Point(20, 180);
            this.txtC.Name = "txtC";
            this.txtC.PlaceholderText = "Input C (0/1)";

            // Input D
            this.txtD.Location = new System.Drawing.Point(20, 210);
            this.txtD.Name = "txtD";
            this.txtD.PlaceholderText = "Input D (0/1)";

            // Output
            this.txtOutput.Location = new System.Drawing.Point(200, 260);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(120, 23);
            this.txtOutput.ReadOnly = true;
            this.txtOutput.PlaceholderText = "Output";

            // Form
            this.ClientSize = new System.Drawing.Size(350, 320);
            this.Controls.Add(this.btnInit);
            this.Controls.Add(this.btnTrain);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.txtD);
            this.Controls.Add(this.txtEpochs);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblEpochs); 
            this.Name = "Form1";
            this.Text = "4-Input AND Gate Trainer";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnInit;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnTest;

        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtD;

        private System.Windows.Forms.TextBox txtEpochs;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblEpochs; 
    }
}
