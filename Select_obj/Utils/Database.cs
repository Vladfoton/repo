using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;

namespace Select_obj.Utils
{
    public class AcadDatabase
    {
        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        public Dictionary<string, Dictionary<byte, ArmType>> armSortaments = new Dictionary<string, Dictionary<byte, ArmType>>(); //сортамент арматуры 
        public Dictionary<string, ArmDetal> vedDetaley = new Dictionary<string, ArmDetal>();  //Ведомость деталей
        public Dictionary<string, KarkasData> karkasList = new Dictionary<string, KarkasData>(); // Список каркасов
        public static string patternArmPoz = @"^(\d[хx])?[ПГХРXP]?\d{1,2}[гBВв]?\s?(\-|\(L=)\d+(.*шт\.\d*)?"; // Шаблон строки арматурной позиции
        public string projectCode = "10-2024-1-КЖ"; // TODO добавить получение данных из блока глобальных параметров

        public static string patternKarkasPoz = @"^(\d[хx])?[КСKC][\w\W]*\d{1,2}((\-|\(L=)\d+)?(.*шт\.\d*)?";


        public short minLenPoz = 50;  //Минимальная длина арматурной позиции (Меньше этой длинны будет считаться подмаркой.
        //public char[] armGradeLevel = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T'};// Порядок сортировки гнутых арматурных позиций

        // Сортамент
        public AcadDatabase(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed)
        {
            // Сортамент
            Dictionary<string, string> armStandartDict = Functions.Functions.SelectDataBlocks(acTrans, acDoc, acCurDb, ed, "Параметры_арматуры"); // Словарь значений атрибутов блока "Параметры_арматуры". Словарь вида {Имя атрибута: Значение атрибута}
            this.armSortaments = CreateArmSortament(armStandartDict);
            // end Сортамент

            // Ведомость деталей
            Dictionary<string, List<string>> vedDetaleyString = Functions.Functions.SelectAllBlocksByPattern(acTrans, acDoc, acCurDb, ed, "^[ПГХРXP]?\\d{1,2}[гвВГ]?-\\d*"); //Ведомость деталей (Строки)
            foreach (KeyValuePair<string, List<string>> vd in vedDetaleyString)
            {
                ArmDetal armdet = ArmDetal.Create(vd.Key, vd.Value[0], this.armSortaments);
                if (armdet != null)
                {
                    if (!vedDetaley.ContainsKey(vd.Key))
                    {
                        vedDetaley.Add(vd.Key, armdet);
                    }
                }
            }
            // end Ведомость деталей

            // Список каркасов
            List<BlockReference> listBlocksKarkas = Functions.Functions.SelectDataBlocksByName(acTrans, acDoc, acCurDb, ed, "Каркас");

            foreach (BlockReference blockRef in listBlocksKarkas)
            {

                if (blockRef != null)
                {
                    Dictionary<string, string> blockAtrs = Functions.Functions.ReadBlockAtr(acTrans, blockRef);
                    //TEST
                    foreach(KeyValuePair<string, string> vd in blockAtrs)
                    {
                        ed.WriteMessage($"***  {vd.Key}   {vd.Value}");
                    }
                    //END TEST

                    KarkasData karkas = KarkasData.Create(blockAtrs, this.armSortaments);
                    if (karkas != null)
                    {
                        if (!this.karkasList.ContainsKey(karkas.Marka))
                        {
                            this.karkasList.Add(karkas.Marka, karkas);
                        }
                        else
                        {
                            if (karkas != this.karkasList[karkas.Marka])
                            {
                                Messages.Message.MessageBoxNoExit($"Имеются несколько блоков с маркой каркаса {karkas.Marka} с разными параметрами. Необходимо или удалить дубликаты или сделать блоки с идентичными данными", "Ошибка в блоках Каркас");
                            }
                        }

                    }

                }
            }
            // end Список каркасов
        }



        private Dictionary<string, Dictionary<byte, ArmType>> CreateArmSortament(Dictionary<string, string> armDataDict)
        ///
        /// Функция распознает строки значений словаря с данными  вида 
        /// {<Имя_атрибута>: "г;А240;ГОСТ30240-2016;(4,0.099);(5,0.154);(6,0.222)"};
        /// и возвращает словарь вида {<суфикс>: {<диаметр>: ArmType}}
        /// 
        {
            Dictionary<string, Dictionary<byte, ArmType>> rezult = new Dictionary<string, Dictionary<byte, ArmType>>();
            foreach (string armData in armDataDict.Values)
            {
                Dictionary<byte, ArmType> armDict = new Dictionary<byte, ArmType>();
                string[] armDataList = armData.Split(';'); // список данных

                if (armDataList.Length > 3)
                {
                    List<string> armDiametrsList = new List<string>(armDataList);
                    string sufix = armDiametrsList[0]; // Суфикс
                    string klass = armDiametrsList[1]; // Класс
                    string standart = armDiametrsList[2]; // Стандарт
                    if (klass == "")
                    {

                        Messages.Message.MessageBoxNoExit($"В строке {armData} не задан параметр Klass.\n Данный вид арматуры не будет добавлен в сортамент. \nНеобходимо указать непустую строку (например A500С). Данный вид арматуры не буден добавлен в сортамент.", "Атрибуты блока \"Параметры_арматуры\" заданы неверно!");
                        continue; //Если класс или стандарт незаполнены то этот вид арматуры не добавляется
                    }

                    if (standart == "")
                    { //Если класс или стандарт незаполнены то этот вид арматуры не добавляется
                        Messages.Message.MessageBoxNoExit($"В строке {armData} не задан параметр Standart.\n Данный вид арматуры не будет добавлен в сортамент. \nНеобходимо указать непустую строку (например ГОСТ 30240-2016). Данный вид арматуры не буден добавлен в сортамент.", "Атрибуты блока \"Параметры_арматуры\" заданы неверно!");
                        continue;
                    }

                    armDiametrsList.RemoveRange(0, 3);
                    foreach (string armDiametr in armDiametrsList)
                    {
                        string[] armDiamMassa = armDiametr.Split(',');
                        if (armDiamMassa.Length == 2)
                        {
                            string diametr = armDiamMassa[0].Trim(new char[] { '(', ')', ' ' });
                            string massa = armDiamMassa[1].Trim(new char[] { '(', ')', ' ' });
                            try
                            {
                                ArmType armtype = ArmType.Create(diametr, sufix, klass, standart, massa);
                                if (armtype != null)
                                {
                                    armDict.Add(byte.Parse(diametr), armtype);
                                }
                                else
                                {
                                    throw new Exception("\n\n Ошибка данных в блоке \"Параметры_арматуры\"");
                                }

                            }
                            catch
                            {
                                Messages.Message.MessageBoxNoExit($"Неудалось распознать данные в блоке \"Параметры_арматуры\" \n  В строке:{armData} \n\n Ошибка произошла  на следующих распознаных исходных данных: \n суфикс {sufix}, Класс {klass}, Стандарт {standart}, Диметр {diametr}, Масса {massa} \n\n Данный диаметр арматуры не будет добавлен в базу данных", "Ошибка в блоке \"Параметры_арматуры\" ");
                            }
                        }
                        else
                        {
                            Messages.Message.MessageBoxNoExit($"Неудалось распознать данные в блоке \"Параметры_арматуры\" \n  В строке:{armData} \n\n Ошибка произошла  на следующих распознаных исходных данных: \n суфикс {sufix}, Класс {klass}, Стандарт {standart}, группа (диаметр, масса): {armDiametr} \n\n Данный диаметр арматуры не распознан и не будет добавлен в базу данных", "Ошибка в блоке \"Параметры_арматуры\" ");
                            continue;
                        }
                    }

                    if (rezult.ContainsKey(sufix))
                    {
                        rezult[sufix] = armDict;
                    }
                    else
                    {
                        rezult.Add(sufix, armDict);
                    }

                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке данных {armData} в блоке \"Параметры_арматуры\" отсутствуют необходимые данные (В строке менее четырех параметров)\n Данный класс арматуры не будет добавлен в базу данных/n ", "Ошибка в блоке \"Параметры_арматуры\" ");
                    return null;
                }



            }
            return rezult;




        }



        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n\nАрматурный сортамент :");
            foreach (KeyValuePair<string, Dictionary<byte, ArmType>> armSortament in this.armSortaments)
            {
                ed.WriteMessage($"\n\nSufix: {armSortament.Key}  :\n");
                Dictionary<byte, ArmType> dataArm = armSortament.Value;
                foreach (ArmType armType in dataArm.Values)
                {
                    ed.WriteMessage($"\nДиаметр: {armType.Diametr}, Класс: {armType.Klass}, Стандарт: {armType.Standart},  Масса 1п.м. {armType.Massa1m}");
                }
            }
            ed.WriteMessage($"\n\nВедомость деталей :");
            foreach (KeyValuePair<string, ArmDetal> detal in this.vedDetaley)
            {
                ed.WriteMessage($"\nМарка: {detal.Key}, Диаметр {detal.Value.ArmType.Diametr}, Длинна: {detal.Value.Length}  Масса: {detal.Value.Massa}  Класс {detal.Value.ArmType.Klass}, Стандарт {detal.Value.ArmType.Standart} IsVedDet {detal.Value.IsVedomostDetaley}");
            }

            ed.WriteMessage($"\n\nСписок каркасов :");
            foreach (KeyValuePair<string, KarkasData> karkasData in this.karkasList)
            {
                ed.WriteMessage($"\nМарка каркаса: {karkasData.Key}, Наименование : {karkasData.Value.Naimenovanie}, Обозначение: {karkasData.Value.Oboznachenie}");
                foreach(Armatura arm in karkasData.Value.ArmList)
                {
                    arm.PrintData(ed);
                }

            }





        }
    }
}









