using GeniyIdiotLibrary;
using GeniyIdiotWinFormsApp;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {     
        private Test test;
        private int questionsCount;
        private int questionNumber;
        private string messageError;


        public MainForm()
        {
            InitializeComponent();
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            CreateUserNameForm();
            questionsCount = test.Questions.Count;
            questionNumber = 0;

            ShowNextQuestion();
            return;
        }

        private void CreateUserNameForm()
        {
            var userNameForm = new UserNameForm();
            userNameForm.ShowDialog();                  
            test = new Test(userNameForm.userNameTextBox.Text);
        }

        private void ShowNextQuestion()
        {        
            questionTextLabel.Text = test.GetCurrentQuestion(test.Questions).Text;

            questionNumber++;
            questionNumberLabel.Text = "Вопрос № " + questionNumber;
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if (test.User != null)
            {
                var userAnswer = GetNumber(out messageError);              
                if (messageError != string.Empty)
                {
                    userAnswerTextBox.Clear();
                    MessageBox.Show(messageError);
                }
                else
                {                   
                    var rightAnswer = test.CurrentQuestion.Answer;
                    test.ProcessAnswer(userAnswer);

                    var endGame = test.Questions.Count == 0;
                    if (endGame)
                    {                     
                        MessageBox.Show(test.SaveResultTest(test.User, questionsCount));
                        userAnswerTextBox.Clear();

                        if (!IsYesOrNo("Пройти ли тест заново?"))
                        {
                            return;
                        }
                        Application.Restart();
                    }
                    userAnswerTextBox.Clear();
                    userAnswerTextBox.Focus();
                    ShowNextQuestion();
                }
            }
            else
            {
                MessageBox.Show("Для начала тестирования необходимо ввести свое имя.\n Задите в \"Меню\" и выберите \"Начать заново\"");
            }
        }

        private bool IsYesOrNo(string str)
        {
            DialogResult dialogResult = MessageBox.Show(str, "", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                return true;
            }          
                return false;
        }

        private int GetNumber(out string errorMessage)
        {
            if (Validation.IsNumberValid(userAnswerTextBox.Text, out int number, out string error_Message))
            {
                errorMessage = string.Empty;
                return number;
            }
            else
            {
                errorMessage = error_Message;
                return -1;
            }
        }
     
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void начатьЗановоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void добавитьВопросToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var addNewQuestion = new AddNewQuestionForm();
            addNewQuestion.ShowDialog();
        }

        private void удалитьВопросToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var deleteQuestionWithAnswer = new DeleteQuestionForm();
            deleteQuestionWithAnswer.ShowDialog();
        }

        private void просмотретьРезультатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resultTestForm = new ResultTestForm();
            resultTestForm.ShowDialog();
        }
    }
}
