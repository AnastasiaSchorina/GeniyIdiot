using Newtonsoft.Json;

namespace GeniyIdiotLibrary
{
    public class User
    {
        public string Diagnosis { get; set; } 
        public int RightAnswersCount { get; set;}        
        public string Name { get; set; }      

        public User(string name)
        {
            Name = name;
        }

       
        [JsonConstructor]
        public User(string name, int rightAnswersCount, string diagnosis)
        {
            Name = name;
            RightAnswersCount = rightAnswersCount;
            Diagnosis = diagnosis;
        }
    }
}
