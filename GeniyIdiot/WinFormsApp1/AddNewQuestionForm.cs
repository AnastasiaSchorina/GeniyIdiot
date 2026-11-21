using GeniyIdiotLibrary;

namespace GeniyIdiotWinFormsApp
{
    public partial class AddNewQuestionForm : Form
    {
        private string messageError;
        public AddNewQuestionForm()
        {
            InitializeComponent();
        }

        private void AddNewQuestionAndAnswerButton_Click(object sender, EventArgs e)
        {
            var addNewAnswer = GetNumber(out messageError);
            if (messageError != string.Empty)
            {
                MessageBox.Show(messageError);
                writeNewAnswerTextBox.Clear();
            }
            else
            {
                QuestionsStorage.Save(new Question(writeNewQuestionTextBox.Text, addNewAnswer));
                this.Close();
            } 
        }

        private int GetNumber(out string messageError)
        {
            try
            {
                messageError = string.Empty;
                return int.Parse(writeNewAnswerTextBox.Text);
            }

            catch (FormatException e)
            {
                messageError = "Введите число в окно №2!";
            }
            catch (OverflowException e)
            {
                messageError = "Введено слишком большое число!";
            }
            catch (Exception e)
            {
                messageError = "Пожалуйста, введите число!";
            }
            return -1;
        }
    }
}
