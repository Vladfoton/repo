using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class ArmType
    {
        
        private byte diametr;
        private string sufix;
        private string klass;
        private string standart;
        private float massa1m;
        private static bool isOK = true;

        public static ArmType Create(string diametr, string sufix, string klass, string standart, string massa1m)
        {
            isOK = true;
            byte diametr_ = ConvertStringAtributeToByte(diametr, "Диаметр", "14");
            if (diametr_ == 0) return null;
            string sufix_  = sufix;
            string klass_ = ConvertStringAtributeToString(klass, "Класс", "А500С");
            if (klass == null) return null;
            string standart_ = ConvertStringAtributeToString(standart, "Стандарт", "ГОСТ 34028-2016");
            if (standart_ == null) return null;
            float massa1m_ = ConvertStringAtributeToFloat(massa1m, "Масса 1п.м.", "1.208");
            if (isOK)
            {
                return new ArmType(diametr, sufix, klass, standart, massa1m);
            }
            else { return null; }
        }

        public ArmType(string diametr, string sufix, string klass, string standart, string massa1m)
        {
            isOK = true;
            this.diametr = ConvertStringAtributeToByte(diametr, "Диаметр", "14");
            this.sufix = sufix;
            this.klass = ConvertStringAtributeToString(klass, "Класс", "А500С");
            this.standart = ConvertStringAtributeToString(standart, "Стандарт", "ГОСТ 34028-2016");
            this.massa1m = ConvertStringAtributeToFloat(massa1m, "Масса 1п.м.", "1.208");
        }



        //_________start setters and getters______________
        //
        #region setters and getters
        public byte Diametr
        {
            get { return this.diametr; }
            set { this.diametr = value; }
        }
        public string Sufix
        {
            get { return this.sufix; }
            set { this.sufix = value; } // Так как суфикс может быть пустым то присваиваем строку напрямую без проверки содержимого
        }
        public string Klass
        {
            get { return this.klass; }
            set { this.klass = ConvertStringAtributeToString(value, "Класс арматуры", "A500C"); }
        }

        public string Standart
        {
            get { return this.standart; }
            set { this.standart = ConvertStringAtributeToString(value, "Стандарт", "ГОСТ 34028-2016"); }
        }

        public float Massa1m
        {
            get { return this.massa1m; }
            set { this.massa1m = value; }
        }
        #endregion setters and getters
        //
        //_________ end setters and getters_______________




        //_________start ConvertersAtributesToData________
        //
        #region СonvertersStringToData

        private static byte ConvertStringAtributeToByte(string strdata, string parametrName, string example)
        ///
        /// Функция пытается преобразовать строку в число типа byte
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 

        {
            isOK = true;
            if (Byte.TryParse(strdata.Trim(), out byte rezult))
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке Armstandarts неверно задан {parametrName} {strdata}. Необходимо указать положительное целое числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                isOK = false;
                return 0;
            }
        }

        private static string ConvertStringAtributeToString(string strdata, string parametrName, string example)
        ///
        /// Функция пытается преобразовать строку в строку
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 
        {
            isOK = true;
            string rezult = strdata.Trim();
            if (rezult != "")
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке Armstandarts неверно задан параметр  {parametrName} {strdata}. Необходимо указать непустую строку (например {example}). Данный вид арматуры не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                isOK = false;
                return null;
            }
        }

        private static float ConvertStringAtributeToFloat(string strdata, string parametrName, string example)
        ///
        /// Функция пытается преобразовать строку в положительное число типа float
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 

        {
            isOK = true;
            if (float.TryParse(strdata.Trim().Replace(',', '.'), out float rezult))
            {
                if (rezult > 0)
                {
                    return rezult;
                }
                else
                {
                   
                    Messages.Message.MessageBoxNoExit($"\nВ блоке Armstandarts неверно задан параметр {parametrName} {strdata}. Необходимо указать ПОЛОЖИТЕЛЬНОЕ числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                    isOK = false;
                    return 0f;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке Armstandarts неверно задан параметр {parametrName} {strdata}.  Необходимо указать числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                isOK = false;
                return 0f;
            }


        }

        #endregion СonvertersStringToData
        //
        //_________ end СonvertersStringToData____________

    }
}
