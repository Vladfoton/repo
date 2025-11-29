using Autodesk.AutoCAD.Windows.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Select_obj.Utils
{
    public class RecognizeFunctions
    {
        #region Recognize vedomost detaley
        public static string VdGetSufix(string marka)
        {   // Распознавание суфикса имени блока ведомости деталей

            string pattern = "^[ПГХРXP]?\\d{1,2}[гвВГ]?-";
            string pattern1 = "\\d{1,2}[гвВГ]?-";
            if (Regex.IsMatch(marka, pattern))
            {
                string sufixString = Convert.ToString(Regex.Match(marka, pattern1));
                sufixString = sufixString.Trim("0123456789 -".ToCharArray());
                if (sufixString == "") sufixString = "_";
                return sufixString;

            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nИмя блока ведомости деталей {marka} не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                return "";
            }


        }

        public static byte VdGetDiametr(string marka)
        // Функция выделяет из имени блока ведомости деталей диаметр и возвращает значение
        {
            string pattern = "^[ПГХРXP]?\\d{1,2}[гвВГ]?-";
            if (Regex.IsMatch(marka, pattern))
            {
                string diametrString = Convert.ToString(Regex.Match(marka, pattern));
                if (Byte.TryParse(diametrString.Trim("ПГХРXPгвВГ -".ToCharArray()), out byte rezult))
                {
                    return rezult;
                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неопределен диаметр {diametrString.Trim("ПГХРXP -".ToCharArray())}. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                    return 0;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} имя блока не соответствует шаблону. Необходимо чтобы имя блока сооответствало шаблону имен для ведомостей деталей (например П10-3 или П12г-1). Данная позиция не буден добавлена в перечень деталей.", "Имя блока ведомости деталей задана неверно!");
                return 0;
            }
        }

        public static uint VdGetLength(string marka, string length)
        {
            // Функция выделяет из имени блока ведомости деталей длину и возвращает значение
            if (UInt32.TryParse(length.Trim(), out uint rezult))
            {
                return rezult;
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр LENGTH {length}. Необходимо указать положительное целое числовое значение (например 1520). Данная позиция не буден добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                return 0u;
            }
        }

        #endregion Recognize vedomost detaley


        #region Recognize arm pozition

        public static byte ArmPozGetDiametr(string marka)
        // Функция выделяет из имени блока ведомости деталей диаметр и возвращает значение
        {
            string pattern = @"^\d{1,2}[^xх][вгГВ]?";
            if (Regex.IsMatch(marka, pattern))
            {
                string diametrString = Convert.ToString(Regex.Match(marka, pattern));
                if (Byte.TryParse(diametrString.Trim("ПГХРXPгвВГ -".ToCharArray()), out byte rezult))
                {
                    return rezult;
                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ строке {marka} неопределен диаметр {diametrString.Trim("ПГХРXP -".ToCharArray())}. Необходимо чтобы строка сооответствала шаблону имен (например 10-3000 или 12г-1000). Данная позиция не буден добавлена в перечень деталей.", "Cтрока выноски задана неверно!");
                    return 0;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nСтрока {marka} не соответствует шаблону. Необходимо чтобы строка сооответствала шаблону имен (например 10-2500 или 12г-500). Данная позиция не буден добавлена в перечень деталей.", "Cтрока выноски задана неверно!");
                return 0;
            }
        }

        public static string ArmPozGetSufix(string marka)
        // Функция выделяет из имени блока ведомости деталей диаметр и возвращает значение
        {
            string pattern = @"^\d{1,2}[^xх][вгГВ]?";
            if (Regex.IsMatch(marka, pattern))
            {
                string sufix = Convert.ToString(Regex.Match(marka, pattern)).Trim("ПГХРXP0123456789 -".ToCharArray());
                if (sufix == "")
                {
                    sufix = "_";
                }

                return sufix;

            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nСтрока {marka} не соответствует шаблону. Необходимо чтобы строка сооответствала шаблону имен (например 10-2000 или 12г-600). Данная позиция не буден добавлена в перечень деталей.", "Cтрока выноски задана неверно!");
                return null;
            }
        }


        public static uint GetCount(string stringData)
        {
            ushort multiple_num = 1;
            ushort count_num = 1;
            string multiple = Convert.ToString(Regex.Match(stringData, @"^\d[xх]")).Trim();  // Выделение Множителя вида 2х10-2000
            string count = Convert.ToString(Regex.Match(stringData, @"шт\.\d*")).Trim();// Выделение количества вида шт.10
            if (multiple != null && multiple != "")
            {
                multiple = multiple.Remove(multiple.Length - 1, 1); // Удаление х
                if (!UInt16.TryParse(multiple, out multiple_num))
                {
                    multiple_num = 0;
                }
            }
            if (count != null && count != "")
            {
                count = count.Substring(3); // Удаление шт.
                if (!UInt16.TryParse(count, out count_num))
                {
                    count_num = 0;
                }
            }

            count_num *= multiple_num;

            return count_num;

        }


        #endregion Recognize arm pozition

        //#region Recognize Steel pozition
        //public static ListPoz GetListSize(string stringData, AcadDatabase db)
        //{
        //    //Функция распознает толщину листа
        //    string patern = @"[MМ]Л\d{1,3}[xх]\d*[xх]\d*"; // Шаблон для листа с размерами в марке вида МЛ4х1000х1000
        //    string patern1 = @"[MМ]Л-\d{1,2}"; // Шаблон для листа с размерами указаных в закладных деталях
        //    if (Regex.IsMatch(stringData, patern))
        //    {
        //        string[] thickness = (Regex.Match(stringData, patern).ToString().Trim(" MМЛ".ToCharArray())).Split("xх".ToCharArray());
        //        if (float.TryParse(thickness[0].Trim(), out float thickness_num) && (UInt16.TryParse(thickness[1].Trim(), out UInt16 size1)) && (UInt16.TryParse(thickness[1].Trim(), out UInt16 size2)))
        //            {

        //            return new ListPoz();

        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    else if(Regex.IsMatch(stringData, patern1)) // Если марка листа лист в закладных деталях
        //    {
        //        //TODO добавить добавление данных листа из закладных 
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //}



        #region Recognize overall

        public static ArmType GetArmType(string marka, string sufix, byte diametr, Dictionary<string, Dictionary<byte, ArmType>> armSort)
        {   // Из сортамента по суфиксу и диаметру возвращает данные арматуры

            if (armSort.ContainsKey(sufix))
            {
                if (armSort[sufix].ContainsKey(diametr))
                {
                    return armSort[sufix][diametr];

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр диаметр {diametr}. Для данного суфикса \"{sufix}\" в арматурном сортаменте отсутствует указанный диаметр. Необходимо либо дополнить сортамент либо изменить диаметр в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                    return null;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"\nВ блоке {marka} неверно задан параметр суфикс {sufix}. Данный суфикс \"{sufix}\" в арматурном сортаменте отсутствует. Необходимо либо дополнить сортамент либо изменить суфикс в детали . Данная позиция не будет добавлена в  перечень деталей.", "Атрибуты блока ведомости деталей заданы неверно!");
                return null;

            }
        }

        #endregion Recognize overall

        public static string GetMarka(string str)
        {
            str = str.Trim().Replace(" ", "");//Удаление пробелов
            string linearArmPozPatern = "^(\\d{1,2}[xх])?([A-IN-ZА-ИН-Я]?[1234568][024568]?[а-я]?)[ -](\\d*)";
            string linearSteelPozPatern = "^(\\d{1,2}[xх])?([MМ][A-ZА-КМ-Я][A_za-zА-Яа-я]?\\d*[A_za-wy-zА-Яа-фц-я]?([xх]\\d*)?([xх]\\d*)?)-(\\d*)";
            string listSteelPozPatern = "^(\\d{1,2}[xх])?([MМ]Л[а-я]?\\d*,?\\d*)([xх]\\d*[xх]\\d*)?-?(\\d*)?";
            string karkasPozPatern = "^(\\d{1,2}[xх])?([KКCС][а-яА-ЯA-Za-z][а-яА-ЯA-Za-z]?\\d*)(-(\\d*))?";
            string zakladnPozPatern = "^(\\d{1,2}[xх])?([МЗТTM][НHнрpд][а-яА-ЯA-Za-z]?\\d*)(-(\\d*))?";

            if (!str.Contains(@"\P")) str += @"\P";

            string marka = string.Empty;
            string len = string.Empty;


            if (Regex.IsMatch(str, linearArmPozPatern)) // Если арматурная позиция
            {
                marka = Regex.Match(str, linearArmPozPatern).Groups[2].Value.Trim().Replace(" ", "");
                len = Regex.Match(str, linearArmPozPatern).Groups[3].Value.Trim().Replace(" ", "");
                return MarkaLen(marka, len);
            }
            else if (Regex.IsMatch(str, linearSteelPozPatern))// Если линейная стальная позиция
            {
                //PrintData(str, linearSteelPozPatern);
                marka = Regex.Match(str, linearSteelPozPatern).Groups[2].Value.Trim().Replace(" ", "");
                len = Regex.Match(str, linearSteelPozPatern).Groups[5].Value.Trim().Replace(" ", "");
                return MarkaLen(marka, len);
            }
            else if (Regex.IsMatch(str, listSteelPozPatern))// Если листовая стальная позиция
            {
                //PrintData(str, listSteelPozPatern);
                marka = Regex.Match(str, listSteelPozPatern).Groups[2].Value.Trim().Replace(" ", "");
                len = Regex.Match(str, listSteelPozPatern).Groups[4].Value.Trim().Replace(" ", "");
                if (Regex.Match(str, listSteelPozPatern).Groups[3].Value.Trim().Replace(" ", "") == "" && Regex.Match(str, listSteelPozPatern).Groups[4].Value.Trim().Replace(" ", "") == "") return string.Empty;
                if (len != "") marka += Regex.Match(str, listSteelPozPatern).Groups[3].Value.Trim().Replace(" ", "");

                return MarkaLen(marka, len);
            }
            else if (Regex.IsMatch(str, karkasPozPatern))// Если каркас
            {
                //PrintData(str, karkasPozPatern);
                marka = Regex.Match(str, karkasPozPatern).Groups[2].Value.Trim().Replace(" ", "");
                len = Regex.Match(str, karkasPozPatern).Groups[4].Value.Trim().Replace(" ", "");
                return MarkaLen(marka, len);
            }
            else if (Regex.IsMatch(str, zakladnPozPatern))// Если закладная деталь
            {
                //PrintData(str, zakladnPozPatern);
                marka = Regex.Match(str, zakladnPozPatern).Groups[2].Value.Trim().Replace(" ", "");
                len = Regex.Match(str, zakladnPozPatern).Groups[4].Value.Trim().Replace(" ", "");
                return MarkaLen(marka, len);
            }

            return string.Empty;
        }

        private static string MarkaLen(string marka, string len)
        {// Функция объединенеия марки и длинны если длинна меньше minLenPoz
            if (uint.TryParse(len, out uint rezult))
            {
                if (rezult < AcadDatabase.minLenPoz)
                {
                    return marka + "-" + len;
                }
            }
            return marka;
        }


        public static uint[] GetLength(string str)
        {
            string len;
            string patern = "(-\\d*)?-(\\d*)";
            //PrintData(str, patern);
            len = Regex.Match(str, patern).Groups[2].Value;
            if (uint.TryParse(len, out uint rezult))
            {
                if (rezult < AcadDatabase.minLenPoz)
                {
                    return new uint[] { 0 };
                }


                else
                {
                    return new uint[] { rezult };
                }
            }
            else
            { return new uint[] { 0 }; }
        }

        public static uint[] GetSize(string str)
        {// Возвращает массив размера позиции. Если в массиве один элемент то это длинна а если 2 то размеры пластины
            uint[] len = GetLength(str);
            if (len[0] != 0)
            {
                return len;
            }
            else
            {

                string paternlist = @"(МЛ\d*)([xх](\d*)[xх](\d*))?";
                if (Regex.IsMatch(str, paternlist))
                {
                    if (Regex.Match(str, paternlist).Length > 4)
                    {
                        string size1 = Regex.Match(str, paternlist).Groups[3].Value;
                        string size2 = Regex.Match(str, paternlist).Groups[4].Value;
                        if (uint.TryParse(size1.Trim(), out uint rezult1) && uint.TryParse(size2.Trim(), out uint rezult2))
                        {
                            return new uint[] { rezult1, rezult2 };
                        }
                    }

                }
                return new uint[] { 0 };
            }
        }

        public static PozitionData GetPozitionData(string str, AcadDatabase db)
        {// Функция возвращает марку PozitionData  из марки элемента например из строки П10г-1 возвращает 10г,  МУ75х6-1000 => МУ75х6
            string linearArmPozPatern = "[ПГХРXP]?(\\d{1,2}[\\S]?)-";
            string linearStellPozPatern = "([МM][А-КО-ЯA-KO-Z]\\d*,?\\d*?[xх]?\\d*[xх]?\\d*[xх]?[А-Яа-я]?)";
            string listPozPatern = "([МM]Л[А-ЯA-Zа-яa-z]?\\d*[,.]?\\d*?)[хx-]";
            if (!Regex.IsMatch(str, "[MМKКTТСC]") && Regex.IsMatch(str, linearArmPozPatern))
            {
                return db.sortament.GetData(Regex.Match(str, linearArmPozPatern).Groups[1].Value);
            }
            else if (!Regex.IsMatch(str, "[MМ]Л") && Regex.IsMatch(str, linearStellPozPatern))
            {
                return db.sortament.GetData(Regex.Match(str, linearStellPozPatern).Groups[0].Value);
            }
            else if (Regex.IsMatch(str, listPozPatern))
            {
                return db.sortament.GetData(Regex.Match(str, listPozPatern).Groups[1].Value);
            }
            return null;
        }




        //public static Pozition RecognizeString(string str, AcadDatabase db)
        //{
        //    string marka = GetMarka(str);
        //    uint[] size = GetSize(str);
        //    uint count = GetCount(str);
        //    if (db.vedDetaleyList.ContainsKey(marka))
        //    {
        //        return new Pozition(marka, db.vedDetaleyList[marka], size, db.vedDetaleyList[marka].pozType == "Арматура", false, count);
        //    }
        //    else
        //    {

        //    }


        //    //}

        //}
    }
}
