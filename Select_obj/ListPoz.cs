using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class ListPoz
    {
        private string marka; //Марка
        private ListPozData listPozData; //Данные из сортамента
        private uint size1; // Размер 1 для штучных позиций
        private uint size2; // Размер 2 для штучных позиций
        private uint square; // Площадь для позиций в м2
        private bool isM2;  // Если поз. в м2 то true, если штучная то false
        private uint count; // Если поз. штучная то количество единиц, если в м2 то count =1

    }
}
