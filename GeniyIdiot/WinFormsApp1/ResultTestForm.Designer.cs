namespace GeniyIdiotWinFormsApp
{
    partial class ResultTestForm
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
            resultTestLabel = new Label();
            resultTestDataGridView = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            closeFormButton = new Button();
            ((System.ComponentModel.ISupportInitialize)resultTestDataGridView).BeginInit();
            SuspendLayout();
            // 
            // resultTestLabel
            // 
            resultTestLabel.AutoSize = true;
            resultTestLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            resultTestLabel.Location = new Point(26, 21);
            resultTestLabel.Name = "resultTestLabel";
            resultTestLabel.Size = new Size(236, 25);
            resultTestLabel.TabIndex = 0;
            resultTestLabel.Text = "Результаты тестирования";
            // 
            // resultTestDataGridView
            // 
            resultTestDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resultTestDataGridView.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            resultTestDataGridView.Location = new Point(26, 64);
            resultTestDataGridView.Name = "resultTestDataGridView";
            resultTestDataGridView.RowHeadersWidth = 51;
            resultTestDataGridView.ScrollBars = ScrollBars.Vertical;
            resultTestDataGridView.Size = new Size(553, 268);
            resultTestDataGridView.TabIndex = 1;
          //  resultTestDataGridView.CellContentClick += ResultTestDataGridView_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Имя";
            Column1.MinimumWidth = 4;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "Кол-во правильных ответов";
            Column2.MinimumWidth = 4;
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Column3
            // 
            Column3.HeaderText = "Диагноз";
            Column3.MinimumWidth = 4;
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // closeFormButton
            // 
            closeFormButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            closeFormButton.Location = new Point(128, 353);
            closeFormButton.Name = "closeFormButton";
            closeFormButton.Size = new Size(280, 42);
            closeFormButton.TabIndex = 2;
            closeFormButton.Text = "Закрыть";
            closeFormButton.UseVisualStyleBackColor = true;
            closeFormButton.Click += CloseFormResultButton_Click;
            // 
            // ResultTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(598, 419);
            Controls.Add(closeFormButton);
            Controls.Add(resultTestDataGridView);
            Controls.Add(resultTestLabel);
            Name = "ResultTestForm";
            Text = "ResultTestForm";
            Load += ResultTestForm_Load;
            ((System.ComponentModel.ISupportInitialize)resultTestDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label resultTestLabel;
        private DataGridView resultTestDataGridView;
        private Button closeFormButton;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
    }
}