namespace DemkaEx.Forms
{
    partial class CaptchaForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanelPictures = new TableLayoutPanel();
            picture1 = new PictureBox();
            picture2 = new PictureBox();
            picture3 = new PictureBox();
            picture4 = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox4 = new PictureBox();
            btnCheck = new Button();
            tableLayoutPanelPictures.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picture1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture4).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanelPictures
            // 
            tableLayoutPanelPictures.ColumnCount = 2;
            tableLayoutPanelPictures.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelPictures.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelPictures.Controls.Add(picture1, 0, 0);
            tableLayoutPanelPictures.Controls.Add(picture2, 1, 0);
            tableLayoutPanelPictures.Controls.Add(picture3, 0, 1);
            tableLayoutPanelPictures.Controls.Add(picture4, 1, 1);
            tableLayoutPanelPictures.Location = new Point(12, 12);
            tableLayoutPanelPictures.Name = "tableLayoutPanelPictures";
            tableLayoutPanelPictures.RowCount = 2;
            tableLayoutPanelPictures.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelPictures.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelPictures.Size = new Size(300, 300);
            tableLayoutPanelPictures.TabIndex = 0;
            // 
            // picture1
            // 
            picture1.BorderStyle = BorderStyle.FixedSingle;
            picture1.Dock = DockStyle.Fill;
            picture1.Location = new Point(0, 0);
            picture1.Margin = new Padding(0);
            picture1.Name = "picture1";
            picture1.Size = new Size(150, 150);
            picture1.SizeMode = PictureBoxSizeMode.StretchImage;
            picture1.TabIndex = 0;
            picture1.TabStop = false;
            picture1.DragDrop += picture_DragDrop;
            picture1.DragEnter += picture_DragEnter;
            picture1.MouseDown += picture_MouseDown;
            // 
            // picture2
            // 
            picture2.BorderStyle = BorderStyle.FixedSingle;
            picture2.Dock = DockStyle.Fill;
            picture2.Location = new Point(150, 0);
            picture2.Margin = new Padding(0);
            picture2.Name = "picture2";
            picture2.Size = new Size(150, 150);
            picture2.SizeMode = PictureBoxSizeMode.StretchImage;
            picture2.TabIndex = 1;
            picture2.TabStop = false;
            picture2.DragDrop += picture_DragDrop;
            picture2.DragEnter += picture_DragEnter;
            picture2.MouseDown += picture_MouseDown;
            // 
            // picture3
            // 
            picture3.BorderStyle = BorderStyle.FixedSingle;
            picture3.Dock = DockStyle.Fill;
            picture3.Location = new Point(0, 150);
            picture3.Margin = new Padding(0);
            picture3.Name = "picture3";
            picture3.Size = new Size(150, 150);
            picture3.SizeMode = PictureBoxSizeMode.StretchImage;
            picture3.TabIndex = 2;
            picture3.TabStop = false;
            picture3.DragDrop += picture_DragDrop;
            picture3.DragEnter += picture_DragEnter;
            picture3.MouseDown += picture_MouseDown;
            // 
            // picture4
            // 
            picture4.BorderStyle = BorderStyle.FixedSingle;
            picture4.Dock = DockStyle.Fill;
            picture4.Location = new Point(150, 150);
            picture4.Margin = new Padding(0);
            picture4.Name = "picture4";
            picture4.Size = new Size(150, 150);
            picture4.SizeMode = PictureBoxSizeMode.StretchImage;
            picture4.TabIndex = 3;
            picture4.TabStop = false;
            picture4.DragDrop += picture_DragDrop;
            picture4.DragEnter += picture_DragEnter;
            picture4.MouseDown += picture_MouseDown;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(pictureBox2, 1, 0);
            tableLayoutPanel2.Controls.Add(pictureBox3, 1, 1);
            tableLayoutPanel2.Controls.Add(pictureBox1, 0, 1);
            tableLayoutPanel2.Controls.Add(pictureBox4, 0, 0);
            tableLayoutPanel2.Location = new Point(329, 12);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(300, 300);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Location = new Point(150, 0);
            pictureBox2.Margin = new Padding(0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 150);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "2";
            pictureBox2.DragDrop += picture_DragDrop;
            pictureBox2.DragEnter += picture_DragEnter;
            pictureBox2.MouseDown += picture_MouseDown;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Dock = DockStyle.Fill;
            pictureBox3.Location = new Point(150, 150);
            pictureBox3.Margin = new Padding(0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(150, 150);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "3";
            pictureBox3.DragDrop += picture_DragDrop;
            pictureBox3.DragEnter += picture_DragEnter;
            pictureBox3.MouseDown += picture_MouseDown;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 150);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Tag = "1";
            pictureBox1.DragDrop += picture_DragDrop;
            pictureBox1.DragEnter += picture_DragEnter;
            pictureBox1.MouseDown += picture_MouseDown;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Dock = DockStyle.Fill;
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Margin = new Padding(0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(150, 150);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "4";
            pictureBox4.DragDrop += picture_DragDrop;
            pictureBox4.DragEnter += picture_DragEnter;
            pictureBox4.MouseDown += picture_MouseDown;
            // 
            // btnCheck
            // 
            btnCheck.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCheck.Location = new Point(216, 318);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(200, 50);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Проверить";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // CaptchaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 376);
            Controls.Add(btnCheck);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanelPictures);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "CaptchaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Капча";
            tableLayoutPanelPictures.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picture1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture4).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelPictures;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnCheck;
        private PictureBox picture1;
        private PictureBox picture2;
        private PictureBox picture3;
        private PictureBox picture4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
    }
}