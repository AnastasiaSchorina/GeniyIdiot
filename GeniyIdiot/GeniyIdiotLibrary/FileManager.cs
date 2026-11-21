
namespace GeniyIdiotLibrary
{
    public class FileManager
    {  
        public static string Read(string path)
        {
            using StreamReader reader = new StreamReader(path);
            return reader.ReadToEnd();
        }

        public static void Overwrite(string path, string data)
        {
            File.WriteAllText(path, data);         
        }

        public static bool Exists(string path)
        {
            return File.Exists(path);
        }
    }
}
