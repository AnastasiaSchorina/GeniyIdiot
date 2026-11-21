using Newtonsoft.Json;

namespace GeniyIdiotLibrary
{
    public class QuestionsStorage
    {       
         private static string path = "Questions.json";

        private static List<Question> Read()
        {
            var fileData= FileManager.Read(path);
            var dataRecords = JsonConvert.DeserializeObject<List<Question>>(fileData);
            return dataRecords;
        }

        public static List<Question> GetAll()
        {
            var questions = new List<Question>();
            if (FileManager.Exists(path))         
            {              
                return Read();
            }            
                questions.Add(new Question("Сколько будет два плюс два умноженное на два?", 6));
                questions.Add(new Question("Бревно нужно распилить на 10 частей, сколько надо сделать распилов?", 9));
                questions.Add(new Question("На двух руках 10 пальцев. Сколько пальцев на 5 руках?", 25));
                questions.Add(new Question("Укол делают каждые пол часа, сколько нужно минут для трех уколов?", 60));
                questions.Add(new Question("Пять свечей горело, две потухли. Сколько свечей осталось?", 2));
               
            SaveQuestions(questions);
            return questions;          
        }

        public static void Save(Question question)
        {
            var questionWithAnswer = GetAll();
            questionWithAnswer.Add(question);
            SaveQuestions(questionWithAnswer);
        }

        public static void SaveQuestions(List<Question> questions)
        {
            var jsonData = JsonConvert.SerializeObject(questions, Formatting.Indented);
            FileManager.Overwrite(path, jsonData);
        }

        public static void Delete(int numberQuestion)
        {
            var questions = Read();
            questions.RemoveAt(numberQuestion-1);        
            SaveQuestions(questions);
        }
    }
}
