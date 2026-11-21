using GeniyIdiotLibrary;

namespace GeniyIdiotConsoleApp
{
    partial class Program
    {
        static void Main(string[] args)
        {
            var questionsCount = 0;
            while (true)
            {
                Console.WriteLine("Введите Ваше имя:");

                var test = new Test(Console.ReadLine());

                questionsCount = test.Questions.Count;
              
                for (var i = 0; i < questionsCount; i++)
                {
                    Console.WriteLine("Вопрос №" + (i + 1));
                    Console.WriteLine(test.GetCurrentQuestion(test.Questions).Text);
              
                    var userAnswer = GetNumber();

                    var rightAnswer = test.CurrentQuestion.Answer;
                    test.ProcessAnswer(userAnswer);                
                }

                Console.WriteLine($"Количество правильных ответов: {test.User.RightAnswersCount}");
                Console.WriteLine(test.SaveResultTest(test.User, questionsCount));

                if (!IsYesOrNo("Пройти ли тест заново? Да/Нет"))
                    break;
            }
            if (IsYesOrNo("Желаете посмотреть результаты? Да/Нет"))
                ShowResultTest();

            if (IsYesOrNo("Желаете добавить новый вопрос? Да/Нет"))
                AddTextQuestionAddAnswerInViewNumber();

            if (IsYesOrNo("Желаете удалить один вопрос? Да/Нет"))
            {
                DisplayAllQuestions();
                DeleteQuestionWithAnswer(questionsCount);
            }
        }

        private static void DisplayAllQuestions()
        {
            var questions = QuestionsStorage.GetAll();
            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine($"№{i + 1} {questions[i].Text} {questions[i].Answer}");
            }
        }

        private static void DeleteQuestionWithAnswer(int questionsCount)
        {
            var numberQuestion = questionsCount + 1;
            while (numberQuestion > questionsCount || numberQuestion == 0)
            {
                Console.WriteLine("Введите номер вопроса для удаления!");
                numberQuestion = GetNumber();           

                if (numberQuestion > questionsCount || numberQuestion == 0)
                    Console.WriteLine("Номер вопроса выходит за пределы количества всех вопросов!");
            }
            QuestionsStorage.Delete(numberQuestion);
        }

        private static void AddTextQuestionAddAnswerInViewNumber()
        {
            Console.WriteLine("Введите свой вопрос!");
            var newQuestion = Console.ReadLine();
            Console.WriteLine("Введите ответ на поставленный вопрос!");      
            var answerToNewQuestion = GetNumber();
            QuestionsStorage.Save(new Question(newQuestion, answerToNewQuestion));
        }

        private static void ShowResultTest()
        {
            var tableFormat = "|| {0,-20} || {1, -20} || {2,-20} ||";
            Console.WriteLine();
            var users = UsersResultStorage.GetAll();
            Console.WriteLine(tableFormat, "Имя", "Кол-во прав.ответов", "Диагноз");
            Console.WriteLine();

            for (var i = 0; i < users.Count; i++)
            {
                Console.WriteLine(tableFormat, users[i].Name, users[i].RightAnswersCount, users[i].Diagnosis);
            }
        }

        private static int GetNumber()
        {            
            while (true)
            {
                if (Validation.IsNumberValid(Console.ReadLine(), out int number, out string errorMessage))
                {
                    errorMessage = string.Empty;
                    return number;
                }            
                    Console.WriteLine(errorMessage);                           
            }
        }

        private static bool IsYesOrNo(string question)
        {
            while (true)
            {
                Console.WriteLine(question);
                var answer = Console.ReadLine().ToLower();
                if (answer == "да")
                    return true;
                if (answer == "нет")
                    return false;
            }
        }
    }
}
