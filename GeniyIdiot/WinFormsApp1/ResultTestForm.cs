
using GeniyIdiotLibrary;

namespace GeniyIdiotWinFormsApp
{
    public partial class ResultTestForm : Form
    {
        public ResultTestForm()
        {
            InitializeComponent();
        }

        private void CloseFormResultButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
               
        private void ResultTestForm_Load(object sender, EventArgs e)
        {
            var users = UsersResultStorage.GetAll();
            foreach (var item in users)
            {
                resultTestDataGridView.Rows.Add(item.Name, item.RightAnswersCount, item.Diagnosis);
            }           
        }
    }
}
