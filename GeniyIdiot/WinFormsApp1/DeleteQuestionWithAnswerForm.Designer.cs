namespace GeniyIdiotWinFormsApp
{
    partial class DeleteQuestionForm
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
            questionsDataGridView = new DataGridView();
            button1 = new Button();
            label1 = new Label();
            formCloseButton = new Button();
            ((System.ComponentModel.ISupportInitialize)questionsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // questionsDataGridView
            // 
            questionsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            questionsDataGridView.Location = new Point(33, 65);
            questionsDataGridView.Name = "questionsDataGridView";
            questionsDataGridView.RowHeadersWidth = 51;
            questionsDataGridView.Size = new Size(707, 311);
            questionsDataGridView.TabIndex = 0;
           // questionsDataGridView.CellContentClick += QuestionsWithAnswersDataGridView_CellContentClick;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(36, 399);
            button1.Name = "button1";
            button1.Size = new Size(280, 42);
            button1.TabIndex = 1;
            button1.Text = "Удалить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += DeleteQuestionButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(36, 20);
            label1.Name = "label1";
            label1.Size = new Size(309, 25);
            label1.TabIndex = 2;
            label1.Text = "Список всех вопросов с ответами";
            // 
            // formCloseButton
            // 
            formCloseButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            formCloseButton.Location = new Point(460, 399);
            formCloseButton.Name = "formCloseButton";
            formCloseButton.Size = new Size(280, 42);
            formCloseButton.TabIndex = 3;
            formCloseButton.Text = "Закрыть";
            formCloseButton.UseVisualStyleBackColor = true;
            formCloseButton.Click += FormCloseButton_Click;
            // 
            // DeleteQuestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(769, 453);
            Controls.Add(formCloseButton);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(questionsDataGridView);
            Name = "DeleteQuestionForm";
            Text = "DeleteQuestionWithAnswer";
            Load += DeleteQuestionForm_Load;
            ((System.ComponentModel.ISupportInitialize)questionsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView questionsDataGridView;
        private Button button1;
        private Label label1;
        private Button formCloseButton;
    }
}