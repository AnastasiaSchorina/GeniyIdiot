namespace GeniyIdiotWinFormsApp
{
    partial class UserNameForm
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
            userNameLabel = new Label();
            userNameTextBox = new TextBox();
            userNameFormCloseButton = new Button();
            closeTestButton = new Button();
            SuspendLayout();
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            userNameLabel.Location = new Point(87, 27);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(124, 31);
            userNameLabel.TabIndex = 0;
            userNameLabel.Text = "Ваше имя";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(44, 75);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(215, 27);
            userNameTextBox.TabIndex = 1;
            // 
            // userNameFormCloseButton
            // 
            userNameFormCloseButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            userNameFormCloseButton.Location = new Point(44, 144);
            userNameFormCloseButton.Name = "userNameFormCloseButton";
            userNameFormCloseButton.Size = new Size(107, 38);
            userNameFormCloseButton.TabIndex = 2;
            userNameFormCloseButton.Text = "ОК";
            userNameFormCloseButton.UseVisualStyleBackColor = true;
            userNameFormCloseButton.Click += userNameFormCloseButton_Click;
            // 
            // closeTestButton
            // 
            closeTestButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            closeTestButton.Location = new Point(181, 144);
            closeTestButton.Name = "closeTestButton";
            closeTestButton.Size = new Size(107, 38);
            closeTestButton.TabIndex = 3;
            closeTestButton.Text = "Выход";
            closeTestButton.UseVisualStyleBackColor = true;
            closeTestButton.Click += ApplicationExitButton_Click;
            // 
            // UserNameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(327, 203);
            Controls.Add(closeTestButton);
            Controls.Add(userNameFormCloseButton);
            Controls.Add(userNameTextBox);
            Controls.Add(userNameLabel);
            Name = "UserNameForm";
            Text = "Как Вас зовут?";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label userNameLabel;
        public TextBox userNameTextBox;
        private Button userNameFormCloseButton;
        private Button closeTestButton;
    }
}