using Newtonsoft.Json;

namespace GeniyIdiotLibrary
{
    public class UsersResultStorage
    {     
        private static string path = "resultTest.json";
        public static void Save(User user)
        {
            var userResults = GetAll();
            userResults.Add(user);
            Save(userResults);        
        }

        public static List<User> GetAll()
        {         
            if (!FileManager.Exists(path))
                {
                return new List<User>();
            }
            var fileData = FileManager.Read(path);
            var userResults= JsonConvert.DeserializeObject<List<User>>(fileData);
            return userResults;          
        }

        static void Save(List<User> usersResults)
        {
            var jsonData = JsonConvert.SerializeObject(usersResults, Formatting.Indented);          
            FileManager.Overwrite(path, jsonData);
        }
    }
}
