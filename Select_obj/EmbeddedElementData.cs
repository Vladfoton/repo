using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    internal class EmbeddedElementData
    {
        private string marka; // Марка закладной Напиример МН1
        private string oboznachenie; // ссылка где закладная разработана Например Серия 1.400.15, вып.1,  10-24-КЖ.И-МН1,  лист 10, и.т.п.
        private string naimenovanie; // Наименование в спецификации Например Закладная деталь МН1, Закладное изделие МН1, и.т.п.

        private bool isDetal;  // если позиция в спецификации должна быть в разделе детали то true, если нет то false
        private bool isAddToVRS; // если позицию нужно добавить в ВРС то true

        private List<Armatura> armList = new List<Armatura>(); // список арматурных позиций входящих в закладную
        private List<StellPozData> stellPoz = new List<StellPozData>(); // список стальных элементов входящих в закладную
        private uint massa;  // масса 1ед закладной детали

        private static string[] EmbeddedElementGradeList = new string[] { "_", "М", "M", "З", "Kп", "КР", "Кр", "KP", "Kp", "С", "C" };// Порядок сортировки закладных
        public uint gradeLevel;  // Индекс для сортировки в спецификации
    }

}
