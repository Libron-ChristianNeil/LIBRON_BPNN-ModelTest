using Backprop;

namespace LIBRON_BPNN_ModelTest
{
    public partial class Form1 : Form
    {
        NeuralNet nn;

        // 4-input AND truth table (16 patterns)
        double[,] trainInputs =
        {
            {0,0,0,0},
            {0,0,0,1},
            {0,0,1,0},
            {0,0,1,1},

            {0,1,0,0},
            {0,1,0,1},
            {0,1,1,0},
            {0,1,1,1},

            {1,0,0,0},
            {1,0,0,1},
            {1,0,1,0},
            {1,0,1,1},

            {1,1,0,0},
            {1,1,0,1},
            {1,1,1,0},
            {1,1,1,1}
        };

        double[] trainOutput =
        {
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            1
        };

        public Form1()
        {
            InitializeComponent();
        }

        // Create NN
        private void btnInit_Click(object sender, EventArgs e)
        {
            nn = new NeuralNet(4, 3, 1);   // 3 hidden neurons
            MessageBox.Show("Neural Network Initialized (4-3-1)");
        }

        // Train NN
        private void btnTrain_Click(object sender, EventArgs e)
        {
            int epochs = Convert.ToInt32(txtEpochs.Text);

            for (int ep = 0; ep < epochs; ep++)
            {
                for (int i = 0; i < 16; i++)
                {
                    nn.setInputs(0, trainInputs[i, 0]);
                    nn.setInputs(1, trainInputs[i, 1]);
                    nn.setInputs(2, trainInputs[i, 2]);
                    nn.setInputs(3, trainInputs[i, 3]);

                    nn.setDesiredOutput(0, trainOutput[i]);

                    nn.learn();
                }
            }

            MessageBox.Show("Training Complete");
        }

        // Test the NN
        private void btnTest_Click(object sender, EventArgs e)
        {
            nn.setInputs(0, Convert.ToDouble(txtA.Text));
            nn.setInputs(1, Convert.ToDouble(txtB.Text));
            nn.setInputs(2, Convert.ToDouble(txtC.Text));
            nn.setInputs(3, Convert.ToDouble(txtD.Text));

            nn.run();
            txtOutput.Text = "" + nn.getOuputData(0);
        }
    }
}
