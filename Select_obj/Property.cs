using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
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







    }
}
