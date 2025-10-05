using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text.RegularExpressions;


namespace Select_obj
{
    public class ArmDetal

        // Класс гнутой или штучной арматурной позиции
    {
        private  const string pattern = @"^[ПГХРXP]";// Шаблон для префиксов гнутых позиций (Марка начинается с символов "ПГХРXP"
        // TODO добавить возможность формирования из базы данных (получение из блока autocad)

        private string marka;
        private ArmType armType;
        private uint length;
        private float massa;
        private bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        private static bool isOK; // Служебная переменная контроля распознавания данных



        public static ArmDetal Create(string marka , string length, Dictionary<string, Dictionary<byte, ArmType>> armsortament)
        {
           
            byte diametr = GetDiametr(marka);
            if (diametr == 0) 
            {
            return null; 
            }
            string sufix = GetSufix(marka);
            if(!isOK)
            { 
            return null; 
            }
            uint lengthUInt = GetLength(marka, length);
            if(lengthUInt == 0) { return null; }

            ArmType armType = GetMassa1pm(marka, sufix, diametr, armsortament);
            if (armType == null) { return null; }

            return new ArmDetal(marka, diametr, sufix,lengthUInt,armType);
            
        }
        private ArmDetal(string marka, byte diametr, string sufix, uint length, ArmType armType)

        {

            this.Marka = marka;
            this.ArmType = armType;
            this.Length = length;
            this.Massa = this.Length * this.ArmType.Massa1m / 1000;
            this.isVedomostDetaley = Regex.IsMatch(this.Marka, pattern);
        }

        #region Setters and Getters

        public string Marka
        {
            get { return this.marka; }
            set { this.marka = value; }
        }

        public ArmType ArmType
        {
            get { return this.armType; }
            set { this.armType = value; }
        }

        public uint Length
        {
            get { return this.length; }
            private set { this.length = value; }
        }
        public float Massa
        {
            get { return this.massa; }
            private set { this.massa = value; }
        }

        public bool IsVedomostDetaley
        {
            get { return this.isVedomostDetaley; }
        }
        #endregion Setters and Getters

        private static uint GetLength(string marka, string length)
        ///
        /// Функция пытается преобразовать строку в число типа Uint
        /// в случае ошибки выводит сообщение об ошибке чтения данных
        /// 

        {
            isOK = true;
            if (UInt32.TryParse(length.Trim(), out uint rezult))
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр LENGTH {length}. Необходимо указать положительное целое числовое значение (например 1520). Данная позиция не буден добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                isOK = false;
                return 0u;
            }
        }

        private static byte GetDiametr(string marka)
            // Функция выделяет из марки диаметр и возвращает значение
        {
            isOK = true;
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
                    isOK = false;
                    return 0;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} имя блока не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                isOK = false;
                return 0;
            }
        }

        private static string GetSufix(string marka)
        {
            isOK = true;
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
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} имя блока не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                isOK = false;
                return "";
            }

        }

        private static ArmType GetMassa1pm(string marka, string sufix, byte diametr, Dictionary<string, Dictionary<byte, ArmType>> armSort)
        {
            isOK = true;
            if (armSort.ContainsKey(sufix))
            {
                if (armSort[sufix].ContainsKey(diametr))
                {
                    return armSort[sufix][diametr];

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр диаметр {diametr}. Для данного суфикса \"{sufix}\" в арматурном сортаменте отсутствует указанный диаметр. Необходимо либо дополнить сортамент либо изменить диаметр в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                    isOK = false;
                    return null;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр суфикс {sufix}. Данный суфикс \"{sufix}\" в арматурном сортаменте отсутствует. Необходимо либо дополнить сортамент либо изменить суфикс в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                isOK = false;
                return null;

            }
        }

    }
}
