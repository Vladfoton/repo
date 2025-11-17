using System;
using System.Windows.Forms;

namespace Messages
{
    public class Message
    {
        public static void MessageBoxAndExit(string message, string title)
        {
            DialogResult result = MessageBox.Show(message + "\n\nПосле нажатия ОК программа будет закрыта!!!", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw new Exception(message+"\n\nПрограмма завершена из-за ошибки в исходных данных. Откорректируйте исходные данные и перезапустите программу.");
        }
        public static void MessageBoxNoExit(string message, string title)
        {
            DialogResult result = MessageBox.Show(message+ "\n\n Нажмите ОК для продолжения или Отмена для выхода из программы", title, MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK) 
            {
                return; 
            }
            else
            {
                throw new Exception("\n\nПрограмма завершена по инициативе пользователя");
            }
        }

        public static bool MessageBoxNoExitReturn(string message, string title)
        {
            DialogResult result = MessageBox.Show(message + "\n\n Нажмите ОК для подтверждения изменений или Отмена для отказа от изменений", title, MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
