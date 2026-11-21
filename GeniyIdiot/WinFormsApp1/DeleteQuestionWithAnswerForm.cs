
using GeniyIdiotLibrary;

namespace GeniyIdiotWinFormsApp
{
    public partial class DeleteQuestionForm : Form
    {
        public DeleteQuestionForm()
        {
            InitializeComponent();
        }

        private void DeleteQuestionButton_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult;
            foreach (DataGridViewRow item in this.questionsDataGridView.SelectedRows)
            {
                dialogResult = MessageBox.Show($"Удалить вопрос под номером {item.Index+1}?", "Удаление вопроса!", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {
                    QuestionsStorage.Delete(item.Index + 1);
                    questionsDataGridView.Rows.RemoveAt(item.Index);                   
                    return;
                }
                return;
            }
            dialogResult = MessageBox.Show("Для удаления выделите всю строку!", "", MessageBoxButtons.OK);
        }

        private void DeleteQuestionForm_Load(object sender, EventArgs e)
        {
            BuildDataGridView();
        }

        private void BuildDataGridView()
        {
            var questions = QuestionsStorage.GetAll();
            questionsDataGridView.ColumnCount = 3;

            questionsDataGridView.Columns[0].Name = "№";
            questionsDataGridView.Columns[0].Width = 50;

            questionsDataGridView.Columns[1].Name = "Вопрос";
            questionsDataGridView.Columns[1].Width = 500;

            questionsDataGridView.Columns[2].Name = "Ответ";
            questionsDataGridView.Columns[2].Width = 100;

            for (int i = 0; i < questions.Count; i++)
            {
                questionsDataGridView.Rows.Add(i + 1, questions[i].Text, questions[i].Answer);
            }
        }

        private void FormCloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
