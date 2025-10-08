using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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


        public static Armatura Create(string stringData)
        {
            return new Armatura();
        }

        #region Setters and Getters

        public string Marka
            { get { return this.marka; } set { this.marka = value; } }

        public ArmType ArmType { get { return this.armType; } set {this.armType = value; } }
        public uint Length { get { return this.length; } set { this.length = value; } }
        public float Massa { get { return this.massa; } set { this.massa = value; } }
        public bool IsVedomostDetaley { get { return this.isVedomostDetaley} set { this.isVedomostDetaley = value; } }
        public bool IsMetrPogony { get { return this.isMetrPogon} set { this.isMetrPogon = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        #endregion Setters and Getters

    }
}
