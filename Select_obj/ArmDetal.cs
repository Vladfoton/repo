using System;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Select_obj
{
    public class ArmDetal
    {
        private  const string pattern = @"^[ПГХРXP]";// Шаблон для префиксов гнутых позиций
        // TODO добавить возможность формирования из базы данных (получение из блока autocad)

        private string marka;
        private ArmType armType;
        private UInt16 length;
        private float massa;
        private bool isVedomostDetaley; // Если позиция в ведомости деталей то true 

        public ArmDetal(string marka, ArmType armType, ushort length)

        {
            this.Marka = marka;
            this.ArmType = armType;
            this.Length = length;
            this.massa = this.Length * ArmType.Massa1m; ;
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

        public UInt16 Length
        {
            get { return this.length; }
            set { this.length = value; }
        }
        public float Massa
        {
            get { return this.massa; }
        }

        public bool IsVedomostDetaley
        {
            get { return this.isVedomostDetaley; }
        }
        #endregion Setters and Getters
    }
}
