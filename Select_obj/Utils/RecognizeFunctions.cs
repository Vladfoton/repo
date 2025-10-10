using Autodesk.AutoCAD.Windows.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Select_obj.Utils
{
    public class RecognizeFunctions
    {
        public static string GetSufix(string marka)
        {

            string pattern = "^[ПГХРXP]?\\d{1,2}[гвВГ]?-";
            string pattern1 = "\\d{1,2}[гвВГ]?-";
            if (Regex.IsMatch(marka, pattern))
            {
                string sufixString = Convert.ToString(Regex.Match(marka, pattern1));
                sufixString = sufixString.Trim("0123456789 -".ToCharArray());
                if (sufixString == "") sufixString = "_";
                return sufixString;

            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nСтрока  {marka} не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                return "";
            }

        }

        public static ArmType GetArmType(string marka, string sufix, byte diametr, Dictionary<string, Dictionary<byte, ArmType>> armSort)
        {
            if (armSort.ContainsKey(sufix))
            {
                if (armSort[sufix].ContainsKey(diametr))
                {
                    return armSort[sufix][diametr];

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр диаметр {diametr}. Для данного суфикса \"{sufix}\" в арматурном сортаменте отсутствует указанный диаметр. Необходимо либо дополнить сортамент либо изменить диаметр в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                    return null;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр суфикс {sufix}. Данный суфикс \"{sufix}\" в арматурном сортаменте отсутствует. Необходимо либо дополнить сортамент либо изменить суфикс в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                return null;

            }
        }

        public static byte GetDiametr(string marka)
        // Функция выделяет из марки диаметр и возвращает значение
        {
            string pattern = "^[ПГХРXP]?\\d{1,2}[гвВГ]?-";
            if (Regex.IsMatch(marka, pattern))
            {
                string diametrString = Convert.ToString(Regex.Match(marka, pattern));
                if (Byte.TryParse(diametrString.Trim("ПГХРXPгвВГ -".ToCharArray()), out byte rezult))
                {
                    return rezult;
                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неопределен диаметр {diametrString.Trim("ПГХРXP -".ToCharArray())}. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                    return 0;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} имя блока не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                return 0;
            }
        }

        public static uint GetLength(string marka, string length)
        {
            if (UInt32.TryParse(length.Trim(), out uint rezult))
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр LENGTH {length}. Необходимо указать положительное целое числовое значение (например 1520). Данная позиция не буден добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                return 0u;
            }
        }


        public static uint GetCount(string stringData)
        {
            ushort multiple_num = 1;
            ushort count_num = 1;
            string multiple = Convert.ToString(Regex.Match(stringData, @"^\d[xх]")).Trim();
            string count = Convert.ToString(Regex.Match(stringData, @"шт\.\d*")).Trim();
            if (multiple != null && multiple != "")
            {
                multiple = multiple.Remove(multiple.Length - 1, 1); // Удаление х
                if (!UInt16.TryParse(multiple, out multiple_num))
                {
                    multiple_num = 1;
                }
            }
            if (count != null && count != "")
            {
                count = count.Substring(3); // Удаление шт.
                if (!UInt16.TryParse(count, out count_num))
                {
                    count_num = 1;
                }
            }

            count_num *= multiple_num;

            return count_num;

        }

    }
}
