using Autodesk.AutoCAD.EditorInput;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;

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
                Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознано количество {count}.  Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                return null; // Если количество равно 0 то позиция не создается
            }

            uint len_num = 0;
            byte diametr_num = 0;
            if (marka != null && marka != "")
            {
                marka = marka.Remove(marka.Length - 1, 1);// Обрезка дефиса
            }
            string len = Convert.ToString(Regex.Match(str1, "[-=]\\d*")).Trim("-= ".ToCharArray()); // обрезка - или =

            if (db.vedDetaley.ContainsKey(marka + "-" + len)) // Проверка есть ли позиция в списке ведомостей деталей
            {
                return new Armatura(db.vedDetaley[marka + "-" + len], count); // Создание арматурной позиции на основе данных в ведомости деталей
            }
            else
            {
                if (UInt32.TryParse(len, out len_num))
                {
                    if (len_num < db.minLenArmPoz)
                    {
                        Messages.Message.MessageBoxNoExit($"В строке {stringData} распознана марка {marka}-{len}.\n Данная марка может быть арматурной деталью, но в ведомости деталей эта марка отсутствует.\n Возможно необходимо добавить позицию в ведомость деталей.\nДанная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                        return null; // Если длинна меньше minLenArmPoz  и эта позиция не из ведомости деталей то позиция не создается
                    }

                    string diametrstr = Convert.ToString(Regex.Match(marka, "^\\d{1,2}")).Trim("-= ".ToCharArray()); // обрезка - или =
                    if (Byte.TryParse(diametrstr, out diametr_num))
                    {
                        string sufix = Convert.ToString(Regex.Match(marka, "[вгВГ]?-")).Trim("-= ".ToCharArray());
                        if (sufix == "") sufix = "_";

                        ArmType armType = GetArmType(stringData, sufix, diametr_num, db);
                        if (armType == null)
                        {
                            return null; 
                        }
                        return new Armatura(marka, armType, len_num, false, true, count);

                    }
                    else
                    {
                        Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознан диаметр. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                        return null; // Без диаметра невозможно создать позицию
                    }

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознана длинна. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                    return null; // Если длинна не распозналась и эта позиция не из ведомости деталей то позиция не создается
                }

            }


        }

        public Armatura(string marka, ArmType armType, uint length, bool isVedomostDetaley, bool isMetrPogony, uint count)
        // Конструктор арматурной позиции из отдельных данных
        {
            this.Marka = marka;
            this.ArmType = armType;
            this.IsMetrPogony = isMetrPogony;
            this.IsVedomostDetaley = isVedomostDetaley;
            if (this.IsMetrPogony)  // Если позиция в погонных метрах то общая длина = длина * количество, а количество =1
            {
                this.Length = length * this.Count;
                this.Count = 1;
            }
            else// Если позиция штучная то длина = длина, а количество =1
            {
                this.Length = length;
                this.Count = count;

            }
            if (this.IsMetrPogony)
                this.Massa = armType.Massa1m; // Если позиция в погонных метрах то масса равна массе 1 пог метра
            else
            {
                this.Massa = armType.Massa1m * this.Length; // Если позиция штучная то масса равна массе 1 пог метра * длинну позиции
            }

        }

        public Armatura(ArmDetal armDetal, uint count)
        // Конструктор арматурной позиции из ведомости деталей
        {
            //new Armatura(armDetal.Marka, armDetal.ArmType, armDetal.Length, armDetal.IsVedomostDetaley, false, count);
            this.Marka = armDetal.Marka;
            this.ArmType = armDetal.ArmType;
            this.Length = armDetal.Length;
            this.IsMetrPogony = false;
            this.IsVedomostDetaley = armDetal.IsVedomostDetaley;
            this.Count = count;
            this.Massa = armDetal.Massa;

        }



        #region Setters and Getters

        public string Marka
        { get { return this.marka; } set { this.marka = value; } }

        public ArmType ArmType { get { return this.armType; } set { this.armType = value; } }
        public uint Length { get { return this.length; } set { this.length = value; } }
        public float Massa 
        { get { return this.massa; } 
            set 
            { 
                this.massa = value;
            } 
        }
        public bool IsVedomostDetaley { get { return this.isVedomostDetaley; } set { this.isVedomostDetaley = value; } }
        public bool IsMetrPogony { get { return this.isMetrPogon; } set { this.isMetrPogon = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        #endregion Setters and Getters



        private static uint ParseCount(string stringData)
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
                    isOK = false;
                }
            }
            if (count != null && count != "")
            {
                count = count.Substring(3); // Удаление шт.
                if (!UInt16.TryParse(count, out count_num))
                {
                    count_num = 1;
                    isOK = false;
                }
            }

            count_num *= multiple_num;

            return count_num;

        }

        private static ArmType GetArmType(string stringData, string sufix, byte diametr, AcadDatabase db)
        {
            isOK = true;
            if (db.armSortaments.ContainsKey(sufix))
            {
                if (db.armSortaments[sufix].ContainsKey(diametr))
                {
                    return db.armSortaments[sufix][diametr];

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ позиции {stringData} неверно задан параметр диаметр {diametr}. Для данного суфикса \"{sufix}\" в арматурном сортаменте отсутствует указанный диаметр. Необходимо либо дополнить сортамент либо изменить диаметр в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                    isOK = false;
                    return null;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ позиции {stringData} неверно задан параметр суфикс {sufix}. Данный суфикс \"{sufix}\" в арматурном сортаменте отсутствует. Необходимо либо дополнить сортамент либо изменить суфикс в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                isOK = false;
                return null;

            }
        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n Марка: {this.Marka} Диаметр: {this.ArmType.Diametr} Длинна: {this.Length} Масса {this.Massa}  Количество {this.Count}  Класс {this.ArmType.Klass}  Стандарт {this.armType.Standart}");

        }
    }
}
