namespace GeniyIdiotLibrary
{
    public class Test
    {
        public User User;
        public List<Question> Questions;
        public Question CurrentQuestion;

        public Test(string name)
        {          
            User = new User(name);
            Questions = QuestionsStorage.GetAll();
        }

        private string GetDiagnoses(int rightAnswersCount, int questionsCount)
        {
            var rightAnswersPercentages = ((double)rightAnswersCount / questionsCount) * 100;

            if (rightAnswersCount == questionsCount)
                return "Гений";
            if (rightAnswersPercentages >= 80)
                return "Талант";
            if (rightAnswersPercentages >= 60)
                return "Нормальный";
            if (rightAnswersPercentages >= 40)
                return "Дурак";
            if (rightAnswersPercentages >= 20)
                return "Кретин";
            return "Идиот";
        }

        private void Remove()
        {
            Questions.Remove(CurrentQuestion);                
        }

        public string SaveResultTest(User user, int questionsCount)
        {
            user.Diagnosis = GetDiagnoses(user.RightAnswersCount, questionsCount);           
            UsersResultStorage.Save(user);
            return $"{user.Name}, ваш диагноз: {user.Diagnosis}.";
        }

        public void ProcessAnswer(int userAnswer)
        {
            if (userAnswer == CurrentQuestion.Answer)
            {
                User.RightAnswersCount++;
            }
            Remove();
        }

        public Question GetCurrentQuestion(List<Question> questions)
        {
            var random = new Random();
            var index = random.Next(questions.Count);
            return CurrentQuestion=questions[index];
        }
    }
}
