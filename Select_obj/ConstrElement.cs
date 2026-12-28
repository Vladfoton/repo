using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class ConstrElement
    {
        private string projectCode; // Шифр проекта (например 01-1-КЖ)
        private string constrName;// Наименование конструкции (Например "Плита Пм1")
        private Dictionary<string, Property> propertyList = new Dictionary<string, Property>(); // словарь вида <level,Property>
        private bool specificationHead; // Шапка одиночной спецификации true - с шапкой, false - без шапки
        private bool vrsType; //тип врс true - групповая, false - одиночная (групповая каждый уровень на отдельной строке, одиночная в одной строке все уровни конструкции
        private bool specificationType; //тип спецификации true - групповая, false - одиночная
        private float multipleVrs; // Коэффициент умножения расхода арматуры в ВРС (Например 1.1)



        public ConstrElement(Property constrFragment)
        {
            this.projectCode = constrFragment.ProjectCode;
            this.constrName = constrFragment.ConstrName;
            this.propertyList.Add(constrFragment.Level, constrFragment);
            this.specificationHead = constrFragment.SpecificationHead;
            this.specificationType = constrFragment.SpecificationType;
            this.vrsType = constrFragment.VrsType;
            this.multipleVrs = constrFragment.MultipleVrs;
        }

        public string ProjectCode
        { get { return this.projectCode; } set { this.projectCode = value; } }
        public string ConstrName { get { return this.constrName; } set { this.constrName = value; } }
        public bool SpecificationHead { get { return this.specificationHead; } set { this.specificationHead = value; } }
        public bool VrsType { get { return this.vrsType; } set { this.vrsType = value; } }
        public bool SpecificationType { get { return this.specificationType; } set { this.specificationType = value; } }
        public float MultipleVrs { get { return this.multipleVrs; } set { this.multipleVrs = value; } }

        public Dictionary<string, Property> PropertyList
        {
            get { return this.propertyList; }
        }


        public void AddPropertyElement(Property property)
        {
            Dictionary<string, Property> rezult = new Dictionary<string, Property>();
            if (property != null)
            {

                if (this.PropertyList.ContainsKey(property.Level))
                {
                    if (this.IsPropertyIdentical(property))
                    {
                        Property property1 = this.PropertyList[property.Level] + property;
                        this.PropertyList[property.Level] = property1;
                    }
                    else
                    {
                        //TODO Добавить проверку была ли для данного конструктивного элемента ручная корректировка данных если была то откорректировать данные в добавляемом элементе и добавить его
                        Messages.Message.MessageBoxNoExit($"\nОшибка в параметрах для конструктивного элемента {this.ConstrName}.\n В блоках parametr для данного элемента заданы разные параметры\n Нажмите ОК чтобы ввести параметры вручную или Отмена для выхода из программы и корректировки блоков parameter в файле Autocad", $"Разные параметры конструктивного элемента {this.ConstrName}");
                        //TODO Добавить блок корректировки данных.
                    }
                }

                else
                {
                    this.PropertyList.Add(property.Level, property);
                }
            }
        }

            public bool IsPropertyIdentical(Property property)
            // Функция сравнивает параметры армирования конструктивного элемента с данными в property
        {
            return ((this.projectCode == property.ProjectCode) && (this.constrName == property.ConstrName) && (this.SpecificationHead == property.SpecificationHead) && (this.SpecificationType == property.SpecificationType) && (this.VrsType == property.VrsType) && (this.MultipleVrs == property.MultipleVrs));
        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n \n Марка конструкции: {this.ConstrName} Шифр: {this.ProjectCode} Шапка спецификации: {this.specificationHead} ВРС групповая {this.vrsType}  Спецификация групповая {this.specificationType}  Множитель для ВРС {this.multipleVrs}");
            foreach (Property property in this.PropertyList.Values)
            {
                ed.WriteMessage($"\nУровень {property.Level}. \n Арматурные элементы:");
                foreach(Armatura arm in property.ArmPozitionsList.Values)
                {
                    arm.PrintData(ed); 
                }
                ed.WriteMessage($"\n Каркасы:");
                foreach (Karkas karkas in property.KarkasList.Values)
                {
                    karkas.PrintData(ed);
                }
            }

        }
    }
}
