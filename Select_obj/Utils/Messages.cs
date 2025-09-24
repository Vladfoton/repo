using System;
using System.Windows.Forms;

namespace Messages
{
    public class Message
    {
        public static void MessageBoxAndExit(string message, string title)
        {
            DialogResult result = MessageBox.Show(message + "\nПосле нажатия ОК программа будет закрыта!!!", title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            throw new Exception(message);
        }
        public static void MessageBoxNoExit(string message, string title)
        {
            DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK) 
            {
                return; 
            }
            else
            {
                throw new Exception("Программа завершена по инициативе пользователя");
            }
        }
    }
}
