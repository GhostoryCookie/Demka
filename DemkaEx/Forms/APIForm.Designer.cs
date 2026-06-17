namespace DemkaEx.Forms
{
    partial class APIForm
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
            btnGet = new Button();
            btnCheck = new Button();
            labelGet = new Label();
            labelCheck = new Label();
            SuspendLayout();
            // 
            // btnGet
            // 
            btnGet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGet.Location = new Point(12, 12);
            btnGet.Name = "btnGet";
            btnGet.Size = new Size(230, 50);
            btnGet.TabIndex = 0;
            btnGet.Text = "Получить данные";
            btnGet.UseVisualStyleBackColor = true;
            btnGet.Click += btnGet_Click;
            // 
            // btnCheck
            // 
            btnCheck.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCheck.Location = new Point(12, 68);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(230, 50);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "Отправить результаты теста";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // labelGet
            // 
            labelGet.AutoSize = true;
            labelGet.Location = new Point(276, 27);
            labelGet.Name = "labelGet";
            labelGet.Size = new Size(190, 20);
            labelGet.TabIndex = 2;
            labelGet.Text = "Нет данных для проверки";
            // 
            // labelCheck
            // 
            labelCheck.AutoSize = true;
            labelCheck.Location = new Point(276, 83);
            labelCheck.Name = "labelCheck";
            labelCheck.Size = new Size(190, 20);
            labelCheck.TabIndex = 3;
            labelCheck.Text = "Нет данных для проверки";
            // 
            // APIForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 133);
            Controls.Add(labelCheck);
            Controls.Add(labelGet);
            Controls.Add(btnCheck);
            Controls.Add(btnGet);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximumSize = new Size(800, 180);
            MinimumSize = new Size(800, 180);
            Name = "APIForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Валидация данных";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGet;
        private Button btnCheck;
        private Label labelGet;
        private Label labelCheck;
    }
}