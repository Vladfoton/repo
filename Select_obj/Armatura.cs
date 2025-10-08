using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Select_obj
{
    public class Armatura
    {

                // Класс арматурной позиции


        // TODO добавить возможность формирования из базы данных (получение из блока autocad)

        private string marka;
        private ArmType armType;
        private uint length;
        private float massa;
        private bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        private bool isMetrPogon; // если поз в пог метрах то true, Если штучная - false
        private uint count; // Количество  Если поз в пог метрах то count =1

        private static bool isOK; // Служебная переменная контроля распознавания данных


        public static Armatura Create(string stringData, AcadDatabase db)
        {
            isOK = true;
            string str1 = Convert.ToString(Regex.Match(stringData, db.patternArmPoz));

            string marka = Convert.ToString(Regex.Match(str1, "[ПГХРXP]?\\d{1,2}[гBВ]?[( -]"));
            uint count = ParseCount(str1); // Распознавание количества с учетом префиксного множителя. Например для марка "2х10-2000, шаг 200, шт.10" количество будет 20
            if (count == 0)

                {
                    Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознано количество. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                    return null; // Если количество равно 0 то позиция не создается
                }

            uint len_num = 0;

            if (marka != null && marka != "")
            {
                marka = marka.Remove(marka.Length - 1, 1);// Обрезка дефиса
            }
            string len = Convert.ToString(Regex.Match(str1, "[-=]\\d*")).Trim("-= ".ToCharArray()); // обрезка - или =
            
            if (db.vedDetaley.ContainsKey(marka+"-"+len)) // Проверка есть ли позиция в списке ведомостей деталей
            {
                return new Armatura(db.vedDetaley[marka + "-" + len], count); // Создание арматурной позиции на основе данных в ведомости деталей
            }
            else
            {
                if(UInt32.TryParse(len, out len_num))
                    {
                    if(len_num < db.minLenArmPoz)
                    {
                        Messages.Message.MessageBoxNoExit($"В строке {stringData} распознана марка {marka}-{len}.\n Данная позиция похожа на деталь так как в настройках указана минимальная длина арматурной позиции {db.minLenArmPoz}мм, но в ведомости деталей эта марка отсутствует.\n Возможно необходимо добавить позицию в ведомость деталей.\nДанная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                        return null; // Если длинна меньше minLenArmPoz  и эта позиция не из ведомости деталей то позиция не создается
                    }


                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознана длинна. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                    return null; // Если длинна не распозналась и эта позиция не из ведомости деталей то позиция не создается
                }

                //TODO Добавить распознавание ArmType

            }

                          
        }

        public Armatura(string marka, ArmType armType, uint length, bool isVedomostDetaley, bool isMetrPogon, uint count)
            // Конструктор арматурной позиции из отдельных данных
        {

            //TODO Заполнить конструктор
        }

        public Armatura(ArmDetal armDetal, uint count)
        // Конструктор арматурной позиции из ведомости деталей
        {
            //TODO Заполнить конструктор
        }



        #region Setters and Getters

        public string Marka
            { get { return this.marka; } set { this.marka = value; } }

        public ArmType ArmType { get { return this.armType; } set {this.armType = value; } }
        public uint Length { get { return this.length; } set { this.length = value; } }
        public float Massa { get { return this.massa; } set { this.massa = value; } }
        public bool IsVedomostDetaley { get { return this.isVedomostDetaley; } set { this.isVedomostDetaley = value; } }
        public bool IsMetrPogony { get { return this.isMetrPogon; } set { this.isMetrPogon = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        #endregion Setters and Getters

        

        private static uint ParseCount(string stringData)
        {
            ushort multiple_num = 1;
            ushort count_num = 1;
            string multiple = Convert.ToString(Regex.Match(stringData, @"^\d[xх]"));
            string count = Convert.ToString(Regex.Match(stringData, @"шт\.\d*"));
            if (multiple != null && multiple != "")
            {
                multiple = multiple.Remove(multiple.Length - 1, 1); // Удаление х
                if(!UInt16.TryParse(multiple, out multiple_num))
                {
                    multiple_num = 0;
                    isOK = false;
                }
            }
            if (count != null && count != "")
            {
                count = count.Substring(3); // Удаление шт.
                if(!UInt16.TryParse(count, out count_num))
                {
                    count_num = 0;
                    isOK = false;
                }
            }

            count_num *= multiple_num;

            return count_num;

        }

    }
}
