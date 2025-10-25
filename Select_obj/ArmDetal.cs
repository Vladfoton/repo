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
        //private static bool isOK; // Служебная переменная контроля распознавания данных
        private bool isMultiple;//// если true то количество умножается на коэффициет property.multipleData для нескольких слоев арматуры (например гнутые позиции не умножаются)
        //  а простые не гнутые стержни умножаются 


        public static ArmDetal Create(string marka , string length, Dictionary<string, Dictionary<byte, ArmType>> armsortament)
        {
           
            byte diametr = RecognizeFunctions.VdGetDiametr(marka);
            if (diametr == 0) 
            {
            return null; 
            }
            string sufix = RecognizeFunctions.VdGetSufix(marka);
            if(sufix =="")
            { 
            return null; 
            }
            uint lengthUInt =  RecognizeFunctions.VdGetLength(marka, length);
            if(lengthUInt == 0) { return null; }

            ArmType armType = RecognizeFunctions.GetArmType(marka, sufix, diametr, armsortament);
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
            this.isMultiple = !Regex.IsMatch(marka, pattern);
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

        public bool IsMultiple
        {
            get { return this.isMultiple; }
        }
        #endregion Setters and Getters


    }
}
