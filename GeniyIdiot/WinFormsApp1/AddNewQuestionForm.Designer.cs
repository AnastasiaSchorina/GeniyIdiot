namespace GeniyIdiotWinFormsApp
{
    partial class AddNewQuestionForm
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
            button1 = new Button();
            addNewQuestionLabel = new Label();
            writeNewQuestionTextBox = new TextBox();
            writeNewAnswerTextBox = new TextBox();
            addNewAnswerLabel = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(98, 174);
            button1.Name = "button1";
            button1.Size = new Size(280, 42);
            button1.TabIndex = 0;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += AddNewQuestionAndAnswerButton_Click;
            // 
            // addNewQuestionLabel
            // 
            addNewQuestionLabel.AutoSize = true;
            addNewQuestionLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addNewQuestionLabel.Location = new Point(26, 9);
            addNewQuestionLabel.Name = "addNewQuestionLabel";
            addNewQuestionLabel.Size = new Size(235, 25);
            addNewQuestionLabel.TabIndex = 1;
            addNewQuestionLabel.Text = "1. Введите новый вопрос";
            // 
            // writeNewQuestionTextBox
            // 
            writeNewQuestionTextBox.Location = new Point(26, 43);
            writeNewQuestionTextBox.Name = "writeNewQuestionTextBox";
            writeNewQuestionTextBox.Size = new Size(428, 27);
            writeNewQuestionTextBox.TabIndex = 3;
            // 
            // writeNewAnswerTextBox
            // 
            writeNewAnswerTextBox.Location = new Point(26, 126);
            writeNewAnswerTextBox.Name = "writeNewAnswerTextBox";
            writeNewAnswerTextBox.Size = new Size(125, 27);
            writeNewAnswerTextBox.TabIndex = 4;
            // 
            // addNewAnswerLabel
            // 
            addNewAnswerLabel.AutoSize = true;
            addNewAnswerLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addNewAnswerLabel.Location = new Point(26, 92);
            addNewAnswerLabel.Name = "addNewAnswerLabel";
            addNewAnswerLabel.Size = new Size(249, 25);
            addNewAnswerLabel.TabIndex = 5;
            addNewAnswerLabel.Text = "2. Введите ответ к вопросу";
            // 
            // AddNewQuestion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(519, 232);
            Controls.Add(addNewAnswerLabel);
            Controls.Add(writeNewAnswerTextBox);
            Controls.Add(writeNewQuestionTextBox);
            Controls.Add(addNewQuestionLabel);
            Controls.Add(button1);
            Name = "AddNewQuestion";
            Text = "Новый вопрос";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label addNewQuestionLabel;
        private TextBox writeNewQuestionTextBox;
        private TextBox writeNewAnswerTextBox;
        private Label addNewAnswerLabel;
    }
}