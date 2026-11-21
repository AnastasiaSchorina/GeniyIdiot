
namespace GeniyIdiotLibrary
{
   public  class Validation
    {
        public static bool IsUserNameValid(string name)
        {
            bool isGetNameUser = false;

            if (name == string.Empty || name.Length <= 1)
                throw new ArgumentException("Имя должно состоять как минимум из 2 букв.");

            foreach (char item in name)
            {
                if (!char.IsLetter(item))
                    throw new ArgumentException("Имя должно состоять только букв.");
            }
                return true;
        }

        public static bool IsNumberValid(string userAnswer,out int number, out string errorMessage)
        {
            try
            {
                errorMessage = string.Empty;
                number = int.Parse(userAnswer);
                return true;
            }

            catch (FormatException e)
            {
                errorMessage = "Введите число!";
            }
            catch (OverflowException e)
            {
                errorMessage = "Введено слишком большое число!";
            }
            catch (Exception e)
            {
                errorMessage = "Пожалуйста, введите число!";
            }
            number = -1;
            return false;
        }
    }
}
