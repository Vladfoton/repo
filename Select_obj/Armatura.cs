using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Xml.Linq;


namespace Select_obj
{
    public class Armatura
    {

        // Класс арматурной позиции

        private string marka;
        private ArmType armType;
        private uint length;
        private float massa;
        private bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        private bool isMetrPogon; // если поз в пог метрах то true, Если штучная - false
        private bool isMultiple; // если true то количество умножается на коэффициет для нескольких слоев арматуры (например гнутые позиции не умножаются)
        private uint count; // Количество  Если поз в пог метрах то count =1
        private uint armGradeLevel;
        public static char[] armGradeList = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T' };// Порядок сортировки гнутых арматурных позиций
        //private static bool isOK; // Служебная переменная контроля распознавания данных


        public static Armatura Create(string stringData, AcadDatabase db, byte armMultiple)
        {
            //isOK = true;
            string str1 = Convert.ToString(Regex.Match(stringData, AcadDatabase.patternArmPoz));
            if(str1 =="")
            {
                Messages.Message.MessageBoxNoExit($"Строка {stringData} не соответствует шаблону арматурной позиции. Данная позиция не будет добавлена в спецификацию", "Строка выноски не распознана!");
                return null;
            }
            string marka = Convert.ToString(Regex.Match(str1, "[ПГХРXP]?\\d{1,2}[гBВв]?[( -]"));
            uint count = RecognizeFunctions.GetCount(str1); // Распознавание количества с учетом префиксного множителя. Например для марка "2х10-2000, шаг 200, шт.10" количество будет 20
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

            string key = marka + "-" + len;
            Detal detal = db.vedDetaleyList.GetData(key);
            if (detal != null) // Проверка есть ли позиция в списке ведомостей деталей
            {
                if (detal.IsMultiple) count *= armMultiple;
                return new Armatura(detal, count);
            }

            //if (db.vedDetaley.ContainsKey(marka + "-" + len)) // Проверка есть ли позиция в списке ведомостей деталей
            //{
            //    if(db.vedDetaley[marka + "-" + len].IsMultiple) count *= armMultiple;
            //    return new Armatura(db.vedDetaley[marka + "-" + len], count); // Создание арматурной позиции на основе данных в ведомости деталей
            //}
            else
            {
                //TODO Заменить на функции Recognize
                if (UInt32.TryParse(len, out len_num))
                {
                    if (len_num < AcadDatabase.minLenPoz)
                    {
                        Messages.Message.MessageBoxNoExit($"В строке {stringData} распознана марка {marka}-{len}.\n Данная марка может быть арматурной деталью, но в ведомости деталей эта марка отсутствует.\n Возможно необходимо добавить позицию в ведомость деталей.\nДанная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                        return null; // Если длина меньше minLenArmPoz  и эта позиция не из ведомости деталей то позиция не создается
                    }

                    diametr_num = RecognizeFunctions.ArmPozGetDiametr(marka);
                    if (diametr_num!=0)
                    {
                        string sufix = RecognizeFunctions.ArmPozGetSufix(marka); 
                        if (sufix == null)
                        {
                            return null;
                        }

                        ArmType armType = RecognizeFunctions.GetArmType(stringData, sufix, diametr_num, db.armSortaments);
                        if (armType == null)
                        {
                            return null; 
                        }


                        return new Armatura(marka, armType, len_num, false, true, count*armMultiple);

                    }
                    else
                    {
                        return null; // Без диаметра невозможно создать позицию
                    }

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознана длина. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                    return null; // Если длина не распозналась и эта позиция не из ведомости деталей то позиция не создается
                }

            }
        }

        public static Armatura Create(string stringData, Dictionary<string, Dictionary<byte, ArmType>> armSortaments)
        {
            // Функция создания арматурной позиции для KarkasData
            //isOK = true;
            string str1 = Convert.ToString(Regex.Match(stringData, AcadDatabase.patternArmPoz));
            if (str1 == "")
            {
                Messages.Message.MessageBoxNoExit($"Строка \"{stringData}\" не соответствует шаблону арматурной позиции. Данная позиция не будет добавлена в спецификацию", "Cтрока выноски не распознана!");
                return null;
            }
            string marka = Convert.ToString(Regex.Match(str1, "[ПГХРXP]?\\d{1,2}[гBВв]?[( -]"));
            uint count = RecognizeFunctions.GetCount(str1); // Распознавание количества с учетом префиксного множителя. Например для марка "2х10-2000, шаг 200, шт.10" количество будет 20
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

                if (UInt32.TryParse(len, out len_num))
                {
                    diametr_num = RecognizeFunctions.ArmPozGetDiametr(marka);
                    if (diametr_num != 0)
                    {
                        string sufix = RecognizeFunctions.ArmPozGetSufix(marka);
                        if (sufix == null)
                        {
                            return null;
                        }

                        ArmType armType = RecognizeFunctions.GetArmType(stringData, sufix, diametr_num, armSortaments);
                        if (armType == null)
                        {
                            return null;
                        }


                        return new Armatura(marka, armType, len_num, false, true, count);

                    }
                    else
                    {
                        return null; // Без диаметра невозможно создать позицию
                    }

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознана длина. Данная позиция не будет добавлена в спецификацию", "Ошибка создания арматурной позиции");
                    return null; // Если длина не распозналась и эта позиция не из ведомости деталей то позиция не создается
                }

            
        }

        public Armatura(string marka, ArmType armType, uint length, bool isVedomostDetaley, bool isMetrPogony, uint count)
        // Конструктор арматурной позиции из отдельных данных
        {
            this.Marka = marka;
            this.ArmType = armType;
            this.IsMetrPogony = isMetrPogony;
            this.IsVedomostDetaley = isVedomostDetaley;
            this.IsMultiple = true;
            if (this.IsMetrPogony)  // Если позиция в погонных метрах то общая длина = длина * количество, а количество =1
            {
                this.Length = length * count;
                this.Count = 1;
            }
            else// Если позиция штучная то длина = длина, а количество =count
            {
                this.Length = length;
                this.Count = count;
            }
            if (this.IsMetrPogony)
                this.Massa = armType.Massa1m; // Если позиция в погонных метрах то масса равна массе 1 пог метра
            else
            {
                this.Massa = armType.Massa1m * this.Length/1000; // Если позиция штучная то масса равна массе 1 пог метра * длинну позиции
            }
            this.armGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.ArmType.Diametr, this.IsMetrPogony, armGradeList);// число для сортировки позиций в спецификации
        }

        public Armatura(Detal detal, uint count)
        // Конструктор арматурной позиции из ведомости деталей (VedDetaley) без обращения к db.armSortaments
        {
            PozitionData poz = detal.PozData;
            byte diametr = RecognizeFunctions.ArmPozGetDiametr(poz.Marka);
            string sufix = RecognizeFunctions.ArmPozGetSufix(poz.Marka);
            string massaStr = poz.Massa.ToString(System.Globalization.CultureInfo.InvariantCulture);

            this.Marka = detal.Marka;
            this.ArmType = ArmType.Create(diametr.ToString(), sufix, poz.Material, poz.Standart, massaStr);
            this.Length = (detal.Size != null && detal.Size.Length > 0) ? detal.Size[0] : 0;
            this.IsMetrPogony = false;
            this.IsMultiple = detal.IsMultiple;
            this.IsVedomostDetaley = detal.IsVedomostDetaley;
            this.Count = count;
            this.Massa = detal.Massa;
            if (this.ArmType != null)
            {
                this.armGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.ArmType.Diametr, this.IsMetrPogony, armGradeList);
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
            this.IsMultiple= armDetal.IsMultiple;
            this.IsVedomostDetaley = armDetal.IsVedomostDetaley;
            this.Count = count;
            this.Massa = armDetal.Massa;
            this.armGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.ArmType.Diametr, this.IsMetrPogony, armGradeList);// число для сортировки позиций в спецификации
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
        public bool IsMultiple { get { return this.isMultiple; } set { this.isMultiple = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        public uint ArmGradeLevel
        { get { return this.armGradeLevel; } set { this.armGradeLevel = value; } }

        #endregion Setters and Getters

        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Armatura other = (Armatura)obj;
            return (this.marka == other.marka)&&(this.armType == other.armType)&&(this.isMetrPogon == other.isMetrPogon)&&(this.isMultiple == other.isMultiple)&&(this.isVedomostDetaley == other.isVedomostDetaley);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (this.marka != null ? StringComparer.Ordinal.GetHashCode(this.marka) : 0);
                hash = hash * 23 + (this.armType != null ? EqualityComparer<ArmType>.Default.GetHashCode(this.armType) : 0);
                hash = hash * 23 + this.isMetrPogon.GetHashCode();
                hash = hash * 23 + this.isMultiple.GetHashCode();
                hash = hash * 23 + this.isVedomostDetaley.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Armatura left, Armatura right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left.Equals(right);
        }

        public static bool operator !=(Armatura left, Armatura right)
        {
            return !(left == right);
        }

        public static Armatura operator +(Armatura thisone, Armatura other)
        {
            if (thisone is null && other is null)
            {
                return null;
            }

            if (thisone is null)
            {
                return Clone(other);
            }

            if (other is null || thisone != other)
            {
                return Clone(thisone);
            }

            Armatura result = Clone(thisone);
            checked
            {
                if (result.isMetrPogon)
                {
                    result.length = thisone.length + other.length;
                }
                else
                {
                    result.count = thisone.count + other.count;
                }
            }

            return result;
        }
        private static Armatura Clone(Armatura source)
        {
            return new Armatura(
                source.marka,
                source.armType,
                source.isMetrPogon ? 1u : source.length,
                source.isVedomostDetaley,
                source.isMetrPogon,
                source.count)
            {
                length = source.length,
                count = source.count,
                massa = source.massa,
                isMultiple = source.isMultiple,
                armGradeLevel = source.armGradeLevel
            };
        }

        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n Марка: {this.Marka} Диаметр: {this.ArmType.Diametr} Длина: {this.Length} Масса {this.Massa}  Количество {this.Count}  Класс {this.ArmType.Klass}  Стандарт {this.armType.Standart}  armGradeLevel : {this.armGradeLevel}");

        }
    }
}
