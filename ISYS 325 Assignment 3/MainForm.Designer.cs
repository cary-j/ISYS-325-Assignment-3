namespace ISYS_325_Assignment_3
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            dealButton = new Button();
            saveHandButton = new Button();
            loadHandButton = new Button();
            cardOnePictureBox = new PictureBox();
            cardOneCheckBox = new CheckBox();
            cardTwoCheckBox = new CheckBox();
            cardTwoPictureBox = new PictureBox();
            cardThreeCheckBox = new CheckBox();
            cardThreePictureBox = new PictureBox();
            cardFourCheckBox = new CheckBox();
            cardFourPictureBox = new PictureBox();
            cardFiveCheckBox = new CheckBox();
            cardFivePictureBox = new PictureBox();
            imageList1 = new ImageList(components);
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)cardOnePictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardTwoPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardThreePictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardFourPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardFivePictureBox).BeginInit();
            SuspendLayout();
            // 
            // dealButton
            // 
            dealButton.Location = new Point(185, 140);
            dealButton.Name = "dealButton";
            dealButton.Size = new Size(131, 40);
            dealButton.TabIndex = 0;
            dealButton.Text = "&Deal";
            dealButton.UseVisualStyleBackColor = true;
            dealButton.Click += dealButton_Click;
            // 
            // saveHandButton
            // 
            saveHandButton.Location = new Point(759, 108);
            saveHandButton.Name = "saveHandButton";
            saveHandButton.Size = new Size(131, 40);
            saveHandButton.TabIndex = 1;
            saveHandButton.Text = "&Save Hand";
            saveHandButton.UseVisualStyleBackColor = true;
            saveHandButton.Click += saveHandButton_Click;
            // 
            // loadHandButton
            // 
            loadHandButton.Location = new Point(981, 108);
            loadHandButton.Name = "loadHandButton";
            loadHandButton.Size = new Size(131, 40);
            loadHandButton.TabIndex = 2;
            loadHandButton.Text = "&Load Hand";
            loadHandButton.UseVisualStyleBackColor = true;
            loadHandButton.Click += loadHandButton_Click;
            // 
            // cardOnePictureBox
            // 
            cardOnePictureBox.Location = new Point(85, 348);
            cardOnePictureBox.Name = "cardOnePictureBox";
            cardOnePictureBox.Size = new Size(175, 244);
            cardOnePictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            cardOnePictureBox.TabIndex = 3;
            cardOnePictureBox.TabStop = false;
            cardOnePictureBox.Click += cardOnePictureBox_Click;
            // 
            // cardOneCheckBox
            // 
            cardOneCheckBox.AutoSize = true;
            cardOneCheckBox.Location = new Point(98, 288);
            cardOneCheckBox.Name = "cardOneCheckBox";
            cardOneCheckBox.Size = new Size(102, 34);
            cardOneCheckBox.TabIndex = 4;
            cardOneCheckBox.Text = "Keep &1";
            cardOneCheckBox.UseVisualStyleBackColor = true;
            cardOneCheckBox.CheckedChanged += cardOneCheckBox_CheckedChanged;
            // 
            // cardTwoCheckBox
            // 
            cardTwoCheckBox.AutoSize = true;
            cardTwoCheckBox.Location = new Point(331, 288);
            cardTwoCheckBox.Name = "cardTwoCheckBox";
            cardTwoCheckBox.Size = new Size(102, 34);
            cardTwoCheckBox.TabIndex = 6;
            cardTwoCheckBox.Text = "Keep &2";
            cardTwoCheckBox.UseVisualStyleBackColor = true;
            cardTwoCheckBox.CheckedChanged += cardTwoCheckBox_CheckedChanged;
            // 
            // cardTwoPictureBox
            // 
            cardTwoPictureBox.Location = new Point(318, 348);
            cardTwoPictureBox.Name = "cardTwoPictureBox";
            cardTwoPictureBox.Size = new Size(175, 244);
            cardTwoPictureBox.TabIndex = 5;
            cardTwoPictureBox.TabStop = false;
            cardTwoPictureBox.Click += cardTwoPictureBox_Click;
            // 
            // cardThreeCheckBox
            // 
            cardThreeCheckBox.AutoSize = true;
            cardThreeCheckBox.Location = new Point(564, 288);
            cardThreeCheckBox.Name = "cardThreeCheckBox";
            cardThreeCheckBox.Size = new Size(102, 34);
            cardThreeCheckBox.TabIndex = 8;
            cardThreeCheckBox.Text = "Keep &3";
            cardThreeCheckBox.UseVisualStyleBackColor = true;
            cardThreeCheckBox.CheckedChanged += cardThreeCheckBox_CheckedChanged;
            // 
            // cardThreePictureBox
            // 
            cardThreePictureBox.Location = new Point(551, 348);
            cardThreePictureBox.Name = "cardThreePictureBox";
            cardThreePictureBox.Size = new Size(175, 244);
            cardThreePictureBox.TabIndex = 7;
            cardThreePictureBox.TabStop = false;
            cardThreePictureBox.Click += cardThreePictureBox_Click;
            // 
            // cardFourCheckBox
            // 
            cardFourCheckBox.AutoSize = true;
            cardFourCheckBox.Location = new Point(798, 288);
            cardFourCheckBox.Name = "cardFourCheckBox";
            cardFourCheckBox.Size = new Size(102, 34);
            cardFourCheckBox.TabIndex = 10;
            cardFourCheckBox.Text = "Keep &4";
            cardFourCheckBox.UseVisualStyleBackColor = true;
            cardFourCheckBox.CheckedChanged += cardFourCheckBox_CheckedChanged;
            // 
            // cardFourPictureBox
            // 
            cardFourPictureBox.Location = new Point(785, 348);
            cardFourPictureBox.Name = "cardFourPictureBox";
            cardFourPictureBox.Size = new Size(175, 244);
            cardFourPictureBox.TabIndex = 9;
            cardFourPictureBox.TabStop = false;
            cardFourPictureBox.Click += cardFourPictureBox_Click;
            // 
            // cardFiveCheckBox
            // 
            cardFiveCheckBox.AutoSize = true;
            cardFiveCheckBox.Location = new Point(1041, 288);
            cardFiveCheckBox.Name = "cardFiveCheckBox";
            cardFiveCheckBox.Size = new Size(102, 34);
            cardFiveCheckBox.TabIndex = 12;
            cardFiveCheckBox.Text = "Keep &5";
            cardFiveCheckBox.UseVisualStyleBackColor = true;
            cardFiveCheckBox.CheckedChanged += cardFiveCheckBox_CheckedChanged;
            // 
            // cardFivePictureBox
            // 
            cardFivePictureBox.Location = new Point(1028, 348);
            cardFivePictureBox.Name = "cardFivePictureBox";
            cardFivePictureBox.Size = new Size(175, 244);
            cardFivePictureBox.TabIndex = 11;
            cardFivePictureBox.TabStop = false;
            cardFivePictureBox.Click += cardFivePictureBox_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "p0.png");
            imageList1.Images.SetKeyName(1, "p1.png");
            imageList1.Images.SetKeyName(2, "p2.png");
            imageList1.Images.SetKeyName(3, "p3.png");
            imageList1.Images.SetKeyName(4, "p4.png");
            imageList1.Images.SetKeyName(5, "p5.png");
            imageList1.Images.SetKeyName(6, "p6.png");
            imageList1.Images.SetKeyName(7, "p7.png");
            imageList1.Images.SetKeyName(8, "p8.png");
            imageList1.Images.SetKeyName(9, "p9.png");
            imageList1.Images.SetKeyName(10, "p10.png");
            imageList1.Images.SetKeyName(11, "p11.png");
            imageList1.Images.SetKeyName(12, "p12.png");
            imageList1.Images.SetKeyName(13, "p13.png");
            imageList1.Images.SetKeyName(14, "p14.png");
            imageList1.Images.SetKeyName(15, "p15.png");
            imageList1.Images.SetKeyName(16, "p16.png");
            imageList1.Images.SetKeyName(17, "p17.png");
            imageList1.Images.SetKeyName(18, "p18.png");
            imageList1.Images.SetKeyName(19, "p19.png");
            imageList1.Images.SetKeyName(20, "p20.png");
            imageList1.Images.SetKeyName(21, "p21.png");
            imageList1.Images.SetKeyName(22, "p22.png");
            imageList1.Images.SetKeyName(23, "p23.png");
            imageList1.Images.SetKeyName(24, "p24.png");
            imageList1.Images.SetKeyName(25, "p25.png");
            imageList1.Images.SetKeyName(26, "p26.png");
            imageList1.Images.SetKeyName(27, "p27.png");
            imageList1.Images.SetKeyName(28, "p28.png");
            imageList1.Images.SetKeyName(29, "p29.png");
            imageList1.Images.SetKeyName(30, "p30.png");
            imageList1.Images.SetKeyName(31, "p31.png");
            imageList1.Images.SetKeyName(32, "p32.png");
            imageList1.Images.SetKeyName(33, "p33.png");
            imageList1.Images.SetKeyName(34, "p34.png");
            imageList1.Images.SetKeyName(35, "p35.png");
            imageList1.Images.SetKeyName(36, "p36.png");
            imageList1.Images.SetKeyName(37, "p37.png");
            imageList1.Images.SetKeyName(38, "p38.png");
            imageList1.Images.SetKeyName(39, "p39.png");
            imageList1.Images.SetKeyName(40, "p40.png");
            imageList1.Images.SetKeyName(41, "p41.png");
            imageList1.Images.SetKeyName(42, "p42.png");
            imageList1.Images.SetKeyName(43, "p43.png");
            imageList1.Images.SetKeyName(44, "p44.png");
            imageList1.Images.SetKeyName(45, "p45.png");
            imageList1.Images.SetKeyName(46, "p46.png");
            imageList1.Images.SetKeyName(47, "p47.png");
            imageList1.Images.SetKeyName(48, "p48.png");
            imageList1.Images.SetKeyName(49, "p49.png");
            imageList1.Images.SetKeyName(50, "p50.png");
            imageList1.Images.SetKeyName(51, "p51.png");
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 661);
            Controls.Add(cardFiveCheckBox);
            Controls.Add(cardFivePictureBox);
            Controls.Add(cardFourCheckBox);
            Controls.Add(cardFourPictureBox);
            Controls.Add(cardThreeCheckBox);
            Controls.Add(cardThreePictureBox);
            Controls.Add(cardTwoCheckBox);
            Controls.Add(cardTwoPictureBox);
            Controls.Add(cardOneCheckBox);
            Controls.Add(cardOnePictureBox);
            Controls.Add(loadHandButton);
            Controls.Add(saveHandButton);
            Controls.Add(dealButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Pocker Hand Simulator";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)cardOnePictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardTwoPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardThreePictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardFourPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardFivePictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button dealButton;
        private Button saveHandButton;
        private Button loadHandButton;
        private PictureBox cardOnePictureBox;
        private CheckBox cardOneCheckBox;
        private CheckBox cardTwoCheckBox;
        private PictureBox cardTwoPictureBox;
        private CheckBox cardThreeCheckBox;
        private PictureBox cardThreePictureBox;
        private CheckBox cardFourCheckBox;
        private PictureBox cardFourPictureBox;
        private CheckBox cardFiveCheckBox;
        private PictureBox cardFivePictureBox;
        private ImageList imageList1;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
    }
}
