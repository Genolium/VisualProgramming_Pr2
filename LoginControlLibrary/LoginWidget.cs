using System;
using System.Security.Cryptography; 
using System.Text;
using System.Windows.Forms;

namespace LoginControlLibrary
{
    public partial class LoginWidget : UserControl
    {
        // Событие успешного входа. Передает логин и хеш пароля.
        public event Action<string, string> OnLoginSuccess;

        // Событие отмены.
        public event Action OnCancel;

        public LoginWidget()
        {
            InitializeComponent();
        }

        // Кнопка "Ввод"
        private void btnOk_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Поле 'Логин' не заполнено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Поле 'Пароль' не заполнено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Хешируем пароль
            string hashedPassword = HashPassword(password);

            // Событие успешного входа
            OnLoginSuccess?.Invoke(login, hashedPassword);
        }

        // Кнопка "Отмена"
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Очищаем поля
            txtLogin.Text = "";
            txtPassword.Text = "";

            // Инициируем событие отмены
            OnCancel?.Invoke();
        }

        // CheckBox "Показать пароль"
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Если галочка стоит, убираем символ-маску. Иначе - возвращаем.
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0'; // отсутствие символа-маски
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        // Метод для хеширования пароля 
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2")); // "x2" для шестнадцатеричного формата
                }
                return builder.ToString();
            }
        }
    }
}
