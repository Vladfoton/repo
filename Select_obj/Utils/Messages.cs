using System;
using System.Drawing;
using System.Security.Policy;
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


    public class ThreeButtonDialog : Form
    {
        public int Choice { get; private set; } = -1;

        public ThreeButtonDialog(
            string message,
            string title,
            string btn0Text,
            string btn1Text,
            string btn2Text,
            MessageBoxIcon icon = MessageBoxIcon.Question)
        {
            Text = title;
            Font = SystemFonts.MessageBoxFont;
            BackColor = SystemColors.Window;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var root = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            // Верхняя белая область: системная иконка + текст
            var contentPanel = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = SystemColors.Window,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(24, 22, 24, 22),
                Margin = new Padding(0),
                Dock = DockStyle.Fill
            };

            Icon sysIcon = GetSystemIcon(icon);
            if (sysIcon != null)
            {
                var picture = new PictureBox
                {
                    Image = sysIcon.ToBitmap(),
                    SizeMode = PictureBoxSizeMode.AutoSize,
                    Margin = new Padding(0, 0, 14, 0)
                };
                contentPanel.Controls.Add(picture, 0, 0);
            }

            var label = new Label
            {
                Text = message,
                AutoSize = true,
                ForeColor = SystemColors.WindowText,
                MaximumSize = new Size(420, 0),
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 0, 0)
            };
            contentPanel.Controls.Add(label, sysIcon != null ? 1 : 0, 0);

            // Нижняя серая полоса с кнопками, как в стандартном MessageBox
            var footer = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = SystemColors.Control,
                ColumnCount = 1,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 10, 12, 10),
                Margin = new Padding(0)
            };

            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(SystemColors.ControlLight))
                {
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                }
            };

            var buttonsPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0)
            };

            var btn0 = CreateButton(btn0Text, 0);
            var btn1 = CreateButton(btn1Text, 1);
            var btn2 = CreateButton(btn2Text, 2);

            buttonsPanel.Controls.AddRange(new Control[] { btn0, btn1, btn2 });
            footer.Controls.Add(buttonsPanel, 0, 0);

            root.Controls.Add(contentPanel, 0, 0);
            root.Controls.Add(footer, 0, 1);
            Controls.Add(root);

            AcceptButton = btn0; // Enter вернёт 0
            CancelButton = btn2; // Esc вернёт 2
        }

        private static Icon GetSystemIcon(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Question:
                    return SystemIcons.Question;
                case MessageBoxIcon.Warning:
                    return SystemIcons.Warning;
                case MessageBoxIcon.Error:
                    return SystemIcons.Error;
                case MessageBoxIcon.Information:
                    return SystemIcons.Information;
                default:
                    return null;
            }
        }

        private Button CreateButton(string text, int buttonIndex)
        {
            var btn = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(88, 26),
                Padding = new Padding(10, 2, 10, 2),
                Margin = new Padding(6, 0, 0, 0),
                UseVisualStyleBackColor = true
            };

            btn.Click += (s, e) =>
            {
                Choice = buttonIndex;
                DialogResult = DialogResult.OK;
                Close();
            };

            return btn;
        }

        public static int Show(
            string message,
            string title,
            string btn0Text,
            string btn1Text,
            string btn2Text,
            MessageBoxIcon icon = MessageBoxIcon.Question)
        {
            using (var form = new ThreeButtonDialog(message, title, btn0Text, btn1Text, btn2Text, icon))
            {
                form.ShowDialog();
                return form.Choice;
            }
        }
    }

}
