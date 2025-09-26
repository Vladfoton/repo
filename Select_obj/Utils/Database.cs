using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Select_obj.Utils
{
    public class Database
    {


        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        Dictionary<string, Dictionary<byte, ArmType>> armSortament; //сортамент арматуры 
        public Database()
        {
            byte d = 10;
            ArmType armtype = ArmType.Create("10", "г", "A240", "ГОСТ 2222", "1.145");
            Dictionary<byte, ArmType> aa= new Dictionary<byte, ArmType>();
            aa.Add(d, armtype);

            armSortament.Add("г", aa);
                }
    }

public class ArmType
{
    private byte diametr;
    private string sufix;
    private string klass;
    private string standart;
    private float massa1m;


        public static ArmType Create(string diametr, string sufix, string klass, string standart, string massa1m)
        {
            bool isOK = true;
            byte diametr_ = ConvertStringAtributeToByte(diametr, "диаметр", "20"); ;
            string sufix_ = sufix;
            string klass_ = klass;
            string standart_ = standart;
            float massa1m_ = ConvertStringAtributeToFloat(massa1m, "Масса 1 м.п.", "1.208");
            if (isOK)
            {
                return new ArmType(diametr, sufix, klass, standart, massa1m);
            }
            else { return null; }

        }
    public ArmType(string diametr, string sufix, string klass, string standart, string massa1m)
    {
        // Конструктор класса
        this.isOK = true;
        this.Diametr = ConvertStringAtributeToByte(diametr, "диаметр", "20"); ;
        this.Sufix = sufix;
        this.Klass = klass;
        this.Standart = standart;
        this.Massa1m = ConvertStringAtributeToFloat(massa1m, "Масса 1 м.п.", "1.208");

    }
    //_________start setters and getters______________
    //
    #region setters and getters
    private byte Diametr
    {
        get { return this.diametr; }
        set { this.diametr = value; }
    }
    private string Sufix
    {
        get { return this.sufix; }
        set { this.sufix = value; } // Так как суфикс может быть пустым то присваиваем строку напрямую без проверки содержимого
    }
    private string Klass
    {
        get { return this.klass; }
        set { this.klass = ConvertStringAtributeToString(value, "Класс арматуры", "A500C"); }
    }

    private string Standart
    {
        get { return this.standart; }
        set { this.standart = ConvertStringAtributeToString(value, "Стандарт", "ГОСТ 34028-2016"); }
    }

    private float Massa1m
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

    private byte ConvertStringAtributeToByte(string strdata, string parametrName, string example)
    ///
    /// Функция пытается преобразовать строку в число типа byte
    /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
    /// 

    {
        if (Byte.TryParse(strdata.Trim(), out byte rezult))
        {
            return rezult;
        }
        else
        {
            Messages.Message.MessageBoxNoExit($"\nВ блоке Armstandarts неверно задан {parametrName} {strdata}. Необходимо указать положительное целое числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                this.isOK = false;
            return 0;
        }
    }

    private string ConvertStringAtributeToString(string strdata, string parametrName, string example)
    ///
    /// Функция пытается преобразовать строку в строку
    /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
    /// 
    {
        string rezult = strdata.Trim();
        if (rezult != "")
        {
            return rezult;
        }
        else
        {
            Messages.Message.MessageBoxAndExit($"\nВ блоке Armstandarts неверно задан {parametrName} {strdata}. Необходимо указать непустую строку (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
            this.isOK = false;
                return null;
        }
    }

    private float ConvertStringAtributeToFloat(string strdata, string parametrName, string example)
    ///
    /// Функция пытается преобразовать строку в положительное число типа float
    /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
    /// 

    {
        if (float.TryParse(strdata.Trim().Replace(',', '.'), out float rezult))
        {
            if (rezult > 0)
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке Armstandarts неверно задан  {parametrName} {strdata}. Необходимо указать ПОЛОЖИТЕЛЬНОЕ числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
                this.isOK = false;
                    return 0f;
            }
        }
        else
        {
            Messages.Message.MessageBoxAndExit($"\nВ блоке Armstandarts неверно задан атрибут  {parametrName} {strdata}.  Необходимо указать числовое значение (например {example}). Данный диаметр не буден добавлен в сортамент.", "Атрибуты блока заданы неверно!");
            this.isOK = false;
            return 0f;
        }


    }

    #endregion СonvertersStringToData
    //
    //_________ end СonvertersStringToData____________
}

}




