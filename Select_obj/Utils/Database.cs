using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Select_obj.Utils
{
    public class AcadDatabase
    {
        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        public Dictionary<string, Dictionary<byte, ArmType>> armSortaments = new Dictionary<string, Dictionary<byte, ArmType>>(); //сортамент арматуры 
        public string armSufixs;
        
        // Сортамент металлопроката
        public Dictionary<string, Dictionary<string,float>> steelSortament = new Dictionary<string, Dictionary<string, float>>();
        public string triangleData = "У;Уголок L;ГОСТ 8509-93;(20х3,0.88);(25х3,1.12);(25х4,1.45);(30х3,1.36);(30х4,1.78);(35х4,2.09);(35х5,2.57);(40х3,1.84);(40х4,2.42);(40х5,2.97);(45х4,2.74);(45х5,3.38);(50х4,3.06);(50х5,3.77);(50х6,4.47);(60х5,4.57);(60х6,5.42);(60х8,7.09);(65х6,5.91);(65х8,7.73);(70х6,6.38);(70х7,7.38);(75х6,6.85);(75х8,8.99);(80х6,7.34);(80х8,9.63);(80х10,11.9);(90х7,9.61);(90х8,10.9);(90х9,12.2);(90х10,15.0);(100х8,12.2);(100х10,15.0);(100х12,17.8);(120х8,14.7);(120х10,18.2);(120х12,21.6);(125х8,15.3);(125х10,19.0);(125х12,22.6);(150х10,23.0);(150х12,27.3);(150х15,33.8);(180х15,40.9);(180х18,48.6);(200х16,48.5);(200х20,59.9);(200х24,71.1);(250х28,104.0);(250х35,128.0)";
        string ShvellerData = "Ш;Швеллер [;ГОСТ 8240-97;(5П,4.84);(8П,7.05);(10П,10.9);(12П,13.3);(14П,15.6);(16П,18.1);(18П,16.3);(20П,18.4);(22П,21.0);(24П,24.0);(27П,27.7);(30П,31.8);(33П,36.5);(36П,53.4);(40П,48.3)";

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
            //this.armSufixs = armSortaments.Keys.ToList();
            this.armSufixs = string.Join("", armSortaments.Keys.ToList());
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









