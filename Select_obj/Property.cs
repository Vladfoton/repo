using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;


namespace Select_obj
{
    /// <summary>
    /// Класс Property с параметрами для формирования спецификаций и ВРС
    /// </summary>
    public class Property
    {
        private string constrName;// Наименование конструкции (Например "Плита Пм1")
        private string level; // Отметка или позиция для групповой спецификации
        private bool specificationHead; // Шапка одиночной спецификации true - с шапкой, false - без шапки
        private bool vrsType; //тип врс true - групповая, false - одиночная
        private bool specificationType; //тип спецификации true - групповая, false - одиночная
        //private Dictionary<string, string[]> vdList; // Словарь ведомость деталей вида {"П10-1", new string[] { "10", "2400", "A500C", "ГОСТ 34028-2016"} (Марка, {Диаметр, Длинна, Класс, Стандарт)
        private float multipleVrs = 1f; // Коэффициент умножения расхода арматуры в ВРС (Например 1.1)
        private string projectCode; // Шифр проекта (например 01-1-КЖ)
        //private Dictionary<string, string[]> armaturaStandart; // "":('ГОСТ 34028-2016', 'А500C');"г":('ГОСТ 34028-2016', 'А240');"в":('ГОСТ 6727-80', 'ВрI)
        private byte multipleData = 1; // Коэффициент умножения количества арматуры (например если 2 слоя то multipleData = 2)
        //public List<string> listOfLeadersAndBlocks;
        private Dictionary<string, Armatura> armPozitionsList = new Dictionary<string, Armatura>(); // Список арматурных позиций
        private Dictionary<string, Karkas> karkasList = new Dictionary<string, Karkas>(); // Список каркасов
        //TODO Добавить словари каркасов, закладных деталей, материалов

        public Property(BlockReference blockRef, Transaction acTrans, Document doc, Database acDb, AcadDatabase db)
        {


            foreach (ObjectId attRefId in blockRef.AttributeCollection)  // Перебор атрибутов блока
            {
                AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                if (attRef != null)
                {
                    switch (attRef.Tag)
                    {
                        case "LEVEL":
                            {
                                this.Level = ConvertStringAtributeToString(attRef);
                                break;
                            }
                        case "SPECIFICATION_HEAD":
                            {
                                this.SpecificationHead = ConvertStringAtributeToBool(attRef);
                                break;
                            }
                        case "VRS_TYPE":
                            {
                                this.VrsType = ConvertStringAtributeToBool(attRef);
                                break;
                            }
                        case "SPECIFICATION_TYPE":
                            this.SpecificationType = ConvertStringAtributeToBool(attRef);
                            break;
                        case "MULTIPLEVRS":
                            {
                                this.MultipleVrs = ConvertStringAtributeToFloat(attRef);
                                break;
                            }
                        case "PROJECTCODE":
                            {
                                this.ProjectCode = ConvertStringAtributeToString(attRef);
                                break;
                            }
                        //case "ARM_STANDART":
                        //    {
                        //        this.ArmaturaStandart = ConvertStringAtributeToDictionaryArmStandart(attRef);
                        //        break;
                        //    }
                        case "CONSTR_NAME":
                            {
                                this.ConstrName = ConvertStringAtributeToString(attRef);
                                break;
                            }
                        case "MULTIPLE_DATA":
                            {

                                this.MultipleData = ConvertStringAtributeToByte(attRef);
                                break;
                            }

                    }
                }
            }
            List<string> listOfLeadersAndBlocks = Functions.Functions.SelectByCoordAndFilter(acTrans, doc, acDb, blockRef, "INSERT,MULTILEADER", "Мультивыноска v1.1");
            foreach (string stringData in listOfLeadersAndBlocks)
            {

                if (Regex.IsMatch(stringData, AcadDatabase.patternArmPoz)) // Если строка соответствует шаблону арматурной позиции
                {
                    Armatura arm = Armatura.Create(stringData, db, this.multipleData);
                    if (arm != null)
                    {
                        if (this.armPozitionsList.ContainsKey(arm.Marka))
                        {
                            this.armPozitionsList[arm.Marka] = this.armPozitionsList[arm.Marka] + arm;
                        }
                        else
                        {
                            this.armPozitionsList.Add(arm.Marka, arm);
                        }
                    }
                }
                else if (Regex.IsMatch(stringData, AcadDatabase.patternKarkasPoz))
                {
                    Karkas karkas = Karkas.Create(stringData, db);
                    if (karkas != null)
                    {
                        if (this.karkasList.ContainsKey(karkas.KarkasData.Marka))
                        {
                            this.karkasList[karkas.KarkasData.Marka] = this.karkasList[karkas.KarkasData.Marka] + karkas;
                        }
                        else
                        {
                            this.karkasList.Add(karkas.KarkasData.Marka, karkas);
                        }
                    }
                }
            }


        }




        //_________start setters and getters______________
        //
        #region setters and getters
        public string Level
        {
            get { return this.level; }
            set { this.level = value; }
        }
        public bool SpecificationHead
        {
            get { return this.specificationHead; }
            set { this.specificationHead = value; }
        }
        public bool VrsType
        {
            get { return this.vrsType; }
            set { this.vrsType = value; }
        }
        public bool SpecificationType
        {
            get { return this.specificationType; }
            set { this.specificationType = value; }
        }
        public float MultipleVrs
        {
            get { return this.multipleVrs; }
            set { this.multipleVrs = value; }
        }
        public string ProjectCode
        {
            get { return this.projectCode; }
            set { this.projectCode = value; }
        }
        //public Dictionary<string, string[]> ArmaturaStandart
        //{
        //    get { return this.armaturaStandart; }
        //    set
        //    {
        //        this.armaturaStandart = value;
        //    }
        //}
        public string ConstrName
        {
            get { return this.constrName; }
            set { this.constrName = value; }
        }
        public byte MultipleData
        {
            get { return this.multipleData; }
            set { this.multipleData = value; }
        }

        public Dictionary<string, Armatura> ArmPozitionsList
        {
            get { return this.armPozitionsList; }
            set { this.armPozitionsList = value; }
        }

        public Dictionary<string, Karkas> KarkasList
        {
            get { return this.karkasList; }
            set { this.karkasList = value; }
        }

        #endregion setters and getters

        //
        //_________ end setters and getters_______________





        //_________start ConvertersAtributesToData________
        //
        #region СonvertersAtributesToData
        private Dictionary<string, string[]> ConvertStringAtributeToDictionaryArmStandart(AttributeReference attRef)
        ///
        /// Функция чтения строки с параметрами арматуры
        /// распознает строку вида 
        ///  "'':('ГОСТ 34028-2016', 'А500C');'г':('ГОСТ 34028-2016', 'А240');'в':('ГОСТ 6727-80', 'ВрI)"
        ///  и возвращает словарь вида key = 'г' , value = {'ГОСТ 34028-2016', 'А240'}
        ///  'г' - Строковый идентификатор
        ///  
        {
            Dictionary<string, string[]> armStandart = new Dictionary<string, string[]>(); ;
            string[] armstr = attRef.TextString.Trim().Split(';');// Список стандартов
            try
            {


                foreach (string s in armstr)
                {
                    string[] armstr1 = s.Split(':');
                    string key = armstr1[0];
                    string[] value = armstr1[1].Split(',');

                    string[] value1 = { value[0].Trim('(', ' ', '\''), value[1].Trim(')', ' ', '\'') };
                    key = key.Trim('\'');

                    armStandart.Add(key, value1);

                }
            }
            catch
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать строку вида \n '':('ГОСТ 34028-2016', 'А500C');'г':('ГОСТ 34028-2016', 'А240');'в':('ГОСТ 6727-80', 'ВрI).\n\n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!");
            }
            return armStandart;
        }

        private float ConvertStringAtributeToFloat(AttributeReference attRef)
        ///
        /// Функция пытается преобразовать строковый атрибут бока в положительное число типа float
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 

        {
            if (float.TryParse(attRef.TextString.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float rezult))
            {
                if (rezult > 0)
                {
                    return rezult;
                }
                else
                {
                    Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать ПОЛОЖИТЕЛЬНОЕ числовое значение. \n\n Откорректируйте данные и перезапустите программу\n", "Атрибуты блока заданы неверно!");
                    return 0f;
                }
            }
            else
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать числовое значение. \n\n Откорректируйте данные и перезапустите программу\n", "Атрибуты блока заданы неверно!");
                return 0f;
            }


        }

        private bool ConvertStringAtributeToBool(AttributeReference attRef)
        ///
        /// Функция пытается преобразовать строковый атрибут бока в Bool  "1"- true; "0" - false
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 
        {
            if (attRef.TextString.Trim() == "1")
            {
                return true;
            }
            else if (attRef.TextString.Trim() == "0")
            {
                return false;
            }
            else
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать числовое значение 1 или 0. \n\n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!");
                return false;
            }

        }

        private string ConvertStringAtributeToString(AttributeReference attRef)
        ///
        /// Функция пытается преобразовать строковый атрибут бока в строку
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 
        {
            string rezult = attRef.TextString.Trim();
            if (rezult != "")
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать непустое значение. \n\n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!");
                return null;
            }

        }

        private byte ConvertStringAtributeToByte(AttributeReference attRef)
        ///
        /// Функция пытается преобразовать строковый атрибут бока в число типа byte
        /// в случае ошибки выводит сообщение об ошибке и завершает работу программы
        /// 

        {
            if (Byte.TryParse(attRef.TextString.Trim(), out byte rezult))
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxAndExit($"\nВ блоке parameters неверно задан атрибут {attRef.Tag}. Необходимо указать целое числовое значение (например 2). \n\n Откорректируйте данные и перезапустите программу\n", "Атрибуты блока заданы неверно!");
                return 0;
            }


        }

        #endregion СonvertersAtributesToData

        //
        //_________end ConvertersAtributesToData__________


        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Property other = (Property)obj;
            return ((this.constrName == other.constrName) && (this.specificationHead == other.specificationHead) && (this.vrsType == other.vrsType) && (this.specificationType == other.specificationType) && (this.multipleVrs == other.multipleVrs) && (this.projectCode == other.projectCode) && (this.level == other.level));
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + (this.constrName?.GetHashCode() ?? 0);
                hash = hash * 23 + this.specificationHead.GetHashCode();
                hash = hash * 23 + this.vrsType.GetHashCode();
                hash = hash * 23 + this.specificationType.GetHashCode();
                hash = hash * 23 + this.multipleVrs.GetHashCode();
                hash = hash * 23 + (this.projectCode?.GetHashCode() ?? 0);
                hash = hash * 23 + (this.level?.GetHashCode() ?? 0);
                return hash;
            }
        }

        public static bool operator ==(Property left, Property right)
        {
            // Обработка null
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            {
                return true;
            }
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }

            return left.Equals(right);
        }

        public static bool operator !=(Property left, Property right)
        {
            return !(left == right);
        }

        public static Property operator +(Property thisone, Property other)
        {
            if (thisone == null)
            {
                return other;
            }
            if (other == null)
            {
                return thisone;
            }
            if (thisone != other) // шапки спецификаций не совпадают - суммирование невозможно
            {
                return thisone;
            }
            foreach (KeyValuePair<string, Armatura> arm in other.ArmPozitionsList) // суммирование арматурных позиций
            {
                if (thisone.ArmPozitionsList.ContainsKey(arm.Key))
                {
                    Armatura rezult = thisone.ArmPozitionsList[arm.Key] + arm.Value;
                    thisone.ArmPozitionsList[arm.Key] = rezult;
                }
                else
                {
                    thisone.ArmPozitionsList.Add(arm.Key, arm.Value);
                }
            }
            foreach (KeyValuePair<string, Karkas> karkas in other.karkasList) // суммирование каркасных позиций
            {
                if (thisone.karkasList.ContainsKey(karkas.Key))
                {
                    Karkas rezult = thisone.karkasList[karkas.Key] + karkas.Value;
                    thisone.karkasList[karkas.Key] = rezult;
                }
                else
                {
                    thisone.karkasList.Add(karkas.Key, karkas.Value);
                }
            }


            //TODO Добавить  суммирование каркасов, закладных, материалов
            return thisone;
        }

    }
}

