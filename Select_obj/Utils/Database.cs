using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Select_obj.Utils
{
    public class DatabaseProject
    {


        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        public Dictionary<string, Dictionary<byte, ArmType>> armSortament = new Dictionary<string, Dictionary<byte, ArmType>>(); //сортамент арматуры 
        public DatabaseProject()
        {
            Dictionary<byte, ArmType> armlist = new Dictionary<byte, ArmType>();
            string aa = "г;А240;ГОСТ30240-2016;(4,0.099);(5,0.154);(6,0.222);(8,0.395);(10,0.617);(12,0.888);(14,1.208);(16,1.578);(18,1.998);(20,2.466);(22,2.984);(25,3.853);(28,4.834);(32,6.313);(36,7.99);(40,9.865)";

            string[] aaa = aa.Split(';');
            List<string> numbersList = new List<string>(aaa);
            string sufix = numbersList[0];
            string klass = numbersList[1];
            string standart = numbersList[2];
            numbersList.RemoveRange(0, 3);
            foreach (string elem in numbersList)
            {
                string[] bbb = elem.Split(',');
                string diametr = bbb[0].Trim(new char[] { '(', ')', ' ' });
                string massa = bbb[1].Trim(new char[] { '(', ')', ' ' });
                ArmType armtype = ArmType.Create(diametr, sufix, klass, standart, massa);
                armlist.Add(byte.Parse(diametr), armtype);
            }
            armSortament.Add(sufix, armlist);
        }







        private Dictionary<byte, ArmType> CreateArmSortament(string armData)
        ///
        /// Функция распознает строку с данными  вида 
        /// "г;А240;ГОСТ30240-2016;(4,0.099);(5,0.154);(6,0.222)";
        /// и возвращает словарь  вида <суфикс>: {<диаметр>: ArmType}
        /// 
        {
            Dictionary<byte, ArmType> armlist = new Dictionary<byte, ArmType>();
            string[] armDataList = armData.Split(';'); // список данных
            if (armDataList.Length > 3)
            {
                List<string> armDiametrsList = new List<string>(armDataList);
                string sufix = armDiametrsList[0]; // Суфикс
                string klass = armDiametrsList[1]; // Класс
                string standart = armDiametrsList[2]; // Стандарт
                armDiametrsList.RemoveRange(0, 3);
                foreach (string armDiametr in armDiametrsList)
                {
                    string[] armDiamMassa = armDiametr.Split(',');
                    string diametr = armDiamMassa[0].Trim(new char[] { '(', ')', ' ' });
                    string massa = armDiamMassa[1].Trim(new char[] { '(', ')', ' ' });
                    try
                    {
                        ArmType armtype = ArmType.Create(diametr, sufix, klass, standart, massa);
                        armlist.Add(byte.Parse(diametr), armtype);
                    }
                    catch
                    {
                        Messages.Message.MessageBoxNoExit($"Неудалось распознать данные в блоке \"Параметры_арматуры\" \n  В строке:{armData} /n Ошибка произошла  на следующих распознаных исходных данных: /n суфикс {sufix}, Класс {klass}, Стандарт {standart}, Диметр {diametr}, Масса {massa} /n/n Данный диаметр арматуры не будет добавлен в базу данных", "Ошибка в блоке \"Параметры_арматуры\" ");
                    }
                }
                return armlist;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"В строке данных {armData} в блоке \"Параметры_арматуры\" отсутствуют необходимые данные (В строке менее четырех параметров)\n Данный класс арматуры не будет добавлен в базу данных/n " , "Ошибка в блоке \"Параметры_арматуры\" ");
                return null;
            }

        }

        


    }
}









