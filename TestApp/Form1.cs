namespace TestApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void loginWidget1_OnCancel()
        {
            MessageBox.Show("Операция входа отменена пользователем.", "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void loginWidget1_OnLoginSuccess(string login, string hashedPassword)
        {
            string message = $"Вход выполнен!\n\nЛогин: {login}\nХеш пароля (SHA256): {hashedPassword}";
            MessageBox.Show(message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
