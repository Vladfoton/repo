using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Select_obj
{
    /// <summary>
    /// Класс Property с параметрами для расчета армирования
    /// </summary>
    public class Property
    {
        private string level; // Отметка или позиция для групповой спецификации
        private bool specificationHead; // Шапка одиночной спецификации true - с шапкой, false - без шапки
        private bool vrsType; //тип врс true - групповая, false - одиночная
        private bool specificationType; //тип спецификации true - групповая, false - одиночная
        private Dictionary<string, string[]> vdList; // Словарь ведомость деталей вида {"П10-1", new string[] { "10", "2400", "A500C", "ГОСТ 34028-2016"} (Марка, {Диаметр, Длинна, Класс, Стандарт)
        private float multipleVrs; // Коэффициент умножения расхода арматуры в ВРС (Например 1.1)
        private string projectCode; // Шифр проекта (например 01-1-КЖ)
        private Dictionary<string, string[]> armaturaStandart; // "":('ГОСТ 34028-2016', 'А500C'),"г":('ГОСТ 34028-2016', 'А240'),"в":('ГОСТ 6727-80', 'ВрI)
        private string constrName;// Наименование конструкции (Например "Плита Пм1")
        private float multipleData; // Коэффициент умножения количества арматуры (например если 2 слоя то multipleData = 2.0)

        public Property(BlockReference blockRef, Transaction acTrans)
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
                                this.Level = attRef.TextString.Trim();
                                break;
                            }
                        case "SPECIFICATION_HEAD":
                            {
                                this.SpecificationHead = attRef.TextString.Trim() == "1" ? true : false;
                                break;
                            }
                        case "VRS_TYPE":
                            {
                                this.VrsType = attRef.TextString.Trim() == "1" ? true : false;
                                break;
                            }
                        case "SPECIFICATION_TYPE":
                            this.SpecificationType = attRef.TextString.Trim() == "1" ? true : false;
                            break;
                        case "MULTIPLEVRS":
                            {
                                if (float.TryParse(attRef.TextString.Trim().Replace(',','.'), out float rezult))
                                {
                                    this.MultipleVrs = rezult;
                                }
                                else
                                {
                                    //ErrorMessage();
                                }
                                break;

                            }
                        case "PROJECTCODE":
                            {
                                this.ProjectCode = attRef.TextString.Trim();
                                break;
                            }
                        case "ARM_STANDART":
                            {
                                this.ArmaturaStandart = ArmStandartRead(attRef.TextString.Trim());
                                break;
                            }
                        case "CONSTR_NAME":
                            {
                                this.ConstrName = attRef.TextString.Trim();
                                break;
                            }
                        case "MULTIPLE_DATA":
                            {
                                this.MultipleData = float.Parse(attRef.TextString.Trim());
                                break;
                            }

                    }
                    Console.WriteLine(attRef.getTextWithFieldCodes());
                    //ed.WriteMessage($"\n{attRef.Tag} : {attRef.TextString}");
                }
            }







            //this.vdList = vdList;




        }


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
        public Dictionary<string, string[]> ArmaturaStandart
        {
            get { return this.armaturaStandart; }
            set {
                this.armaturaStandart = value;
            }
        }
        public string ConstrName
        {
            get { return this.constrName; }
            set { this.constrName = value; }
        }
        public float MultipleData
        {
            get { return this.multipleData; }
            set { this.multipleData = value; }
        }
        #endregion setters and getters


        private Dictionary<string, string[]> ArmStandartRead(string stroka)
        ///
        /// Функция чтения строки с параметрами арматуры
        /// распознает строку вида 
        ///  "'':('ГОСТ 34028-2016', 'А500C');'г':('ГОСТ 34028-2016', 'А240');'в':('ГОСТ 6727-80', 'ВрI)"
        ///  и возвращает словарь вида key = 'г' , value = {'ГОСТ 34028-2016', 'А240'}
        ///  
        {
            string[] armstr = stroka.Split(';');
            Dictionary<string, string[]> armStandart = new Dictionary<string, string[]>(); ;
            foreach (string s in armstr)
            {
                string[] armstr1 = s.Split(':');
                string key = armstr1[0];
                string[] value = armstr1[1].Split(',');

                string[] value1 = { value[0].Trim('(', ' ', '\''), value[1].Trim(')', ' ', '\'') };
                key = key.Trim('\'');

                armStandart.Add(key, value1);
            }
            return armStandart;
        }

        private void ErrorMessage(string atrName, bool exit)
        {
            DialogResult result = MessageBox.Show($"В блоке parameters неверно задан атрибут {atrName}. \n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!", exit ? MessageBoxButtons.OKCancel: MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (exit&&(result == DialogResult.Cancel))
            {
                //
            }
        }







    }
}
