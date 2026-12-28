using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Select_obj.Utils
{
    public class AcadDatabase
    {
        public Sortament sortament = new Sortament();
        public VedDetaley vedDetaleyList = new VedDetaley();
        public  static short minLenPoz = 50;  //Минимальная длина линейной позиции (Меньше этой длинны будет считаться подмаркой.
        public Dictionary<string, EmbeddedElementData> embededElementsList = new Dictionary<string, EmbeddedElementData>(); // Список каркасов или закладных деталей

        // Данные для сортамента
        private string[] PozParameters = new string[] // строки данных для сортамента
        {"МУ;Уголок L;ГОСТ 8509-93;C245;ГОСТ 27772-88;(20х3:0.88);(25х3:1.12);(25х4:1.45);(30х3:1.36);(30х4:1.78);(35х4:2.09);(35х5:2.57);(40х3:1.84);(40х4:2.42);(40х5:2.97);(45х4:2.74);(45х5:3.38);(50х4:3.06);(50х5:3.77);(50х6:4.47);(60х5:4.57);(60х6:5.42);(60х8:7.09);(65х6:5.91);(65х8:7.73);(70х6:6.38);(70х7:7.38);(75х6:6.85);(75х8:8.99);(80х6:7.34);(80х8:9.63);(80х10:11.9);(90х7:9.61);(90х8:10.9);(90х9:12.2);(90х10:15.0);(100х8:12.2);(100х10:15.0);(100х12:17.8);(120х8:14.7);(120х10:18.2);(120х12:21.6);(125х8:15.3);(125х10:19.0);(125х12:22.6);(150х10:23.0);(150х12:27.3);(150х15:33.8);(180х15:40.9);(180х18:48.6);(200х16:48.5);(200х20:59.9);(200х24:71.1);(250х28:104.0);(250х35:128.0)",
         "МУ;Уголок L;ГОСТ 8510-86;C245;ГОСТ 27772-88;(25х16х3:0.91);(30х20х3:1.12);(30х20х4:1.46);(32х20х3:1.17);(32х20х4:1.52);(40х25х3:1.48);(40х25х4:1.94);(40х25х5:2.37);(40х30х4:2.26);(40х30х5:2.46);(45х28х3:1.68);(45х28х4:2.2);(50х32х3:1.9);(50х32х4:2.4);(56х36х4:2.81);(56х36х5:3.46);(63х40х4:3.17);(63х40х5:3.91);(63х40х6:4.63);(63х40х8:6.03);(65х50х5:4.36);(65х50х6:5.18);(65х50х7:5.98);(65х50х8:6.77);(70х45х5:4.39);(75х50х5:4.79);(75х50х6:5.69);(75х50х7:6.57);(75х50х8:7.43);(80х50х5:4.49);(80х50х6:5.92);(80х60х6:6.39);(80х60х7:7.39);(80х60х8:8.37);(90х56х6:6.7);(90х56х8:8.77);(100х63х6:7.53);(100х63х7:8.7);(100х63х8:9.87);(100х63х10:12.14);(100х65х7:8.81);(100х65х8:9.99);(100х65х10:12.3);(110х70х8:10.93);(125х80х7:11.04);(125х80х8:12.58);(125х80х10:15.47);(125х80х12:18.34);(140х90х8:14.13);(140х90х10:17.46);(160х100х9:17.96);(160х100х10:19.85);(160х100х12:23.58);(160х100х14:27.26);(180х100х10:22.2);(180х100х12:26.4);(200х125х11:27.37);(200х125х12:29.74);(200х125х14:34.43);(200х125х16:39.07)",
         "МШ;Швеллер [;ГОСТ 8240-97;C245;ГОСТ 27772-88;(5П:4.84);(8П:7.05);(10П:10.9);(12П:13.3);(14П:15.6);(16П:18.1);(18П:16.3);(20П:18.4);(22П:21.0);(24П:24.0);(27П:27.7);(30П:31.8);(33П:36.5);(36П:53.4);(40П:48.3);(5У:4.84);(8У:7.05);(10У:10.9);(12У:13.3);(14У:15.6);(16У:18.1);(18У:16.3);(20У:18.4);(22У:21.0);(24У:24.0);(27У:27.7);(30У:31.8);(33У:36.5);(36У:53.4);(40У:48.3)",
         "МД;Двутавр I;ГОСТ 8239-89;C245;ГОСТ 27772-88;(10:9.46);(12:11.5);(14:13.7);(16:15.9);(18:18.4);(20:21.0);(22:24.0);(24:27.3);(27:31.5);(30:36.5);(33:42.2);(36:48.6);(40:57.0);(45:66.5);(50:78.5);(55:92.6);(60:108.0)",
         "_;%%c;ГОСТ30240-2016;А500C;ГОСТ30240-2016;(4:0.099);(5:0.154);(6:0.222);(8:0.395);(10:0.617);(12:0.888);(14:1.208);(16:1.578);(18:1.998);(20:2.466);(22:2.984);(25:3.853);(28:4.834);(32:6.313);(36:7.99);(40:9.865)",
         "_;%%c;ГОСТ30240-2016;А240;ГОСТ30240-2016;(4г:0.099);(5г:0.154);(6г:0.222);(8г:0.395);(10г:0.617);(12г:0.888);(14г:1.208);(16г:1.578);(18г:1.998);(20г:2.466);(22г:2.984);(25г:3.853);(28г:4.834);(32г:6.313);(36г:7.99);(40г:9.865)",
         "_;%%c;ГОСТ6727-80;Вр1;ГОСТ6727-80;(3в:0.052);(4в:0.092);(5в:0.144)",
         "МЛ;Лист -;ГОСТ 19903-2015;C245;ГОСТ 27772-88;(0,4:3.14);(0,45:3.5325);(0,5:3.925);(0,55:4.3175);(0,6:4.71);(0,63:4.9455);(0,65:5.1025);(0,7:5.495);(0,75:5.8875);(0,8:6.28);(0,9:7.065);(1,0:7.85);(1,2:9.42);(1,3:10.205);(1,4:10.99);(1,5:11.775);(1,6:12.56);(1,8:14.13);(2,0:15.7);(2,2:17.27);(2,5:19.625);(2,8:21.98);(3,0:23.55);(3,2:25.12);(3,5:27.475);(3,8:29.83);(3,9:30.615);(4,0:31.4);(4,5:35.324997);(5:39.25);(5,5:43.175);(6:47.1);(6,5:51.025);(7:54.95);(7,5:58.875);(8:62.8);(8,5:66.725);(9:70.65);(9,5:74.575);(10:78.5);(10,5:82.425);(11:86.35);(11,5:90.275);(12:94.2);(12,5:98.125);(13:102.05);(13,5:105.975);(14:109.9);(14,5:113.825);(15:117.75);(15,5:121.675);(16:125.6);(16,5:129.525);(17:133.45);(17,5:137.375);(18:141.3);(18,5:145.225);(19:149.15);(19,5:153.075);(20:157.0);(20,5:160.925);(21:164.85);(21.5:168.775);(22:172.7);(22,5:176.625;(23:180.55);(23,5:184.475);(24:188.4);(24,5:192.325);(25:196.25);(25,5:200.175);(26:204.1);(27:211.95);(28:219.8);(29:227.65);(30:235.5);(31:243.35);(34:266.9);(36:282.6);(38:298.3);(40:314.0);(42:329.7);(45:353.25);(48:376.8);(50:392.5);(52:408.2);(55:431.75);(58:455.3);(60:471.0);(62:486.7);(65:510.25);(68:533.8);(70:549.5);(72:565.2);(75:588.75);(78:612.3);(80:628.0);(82:643.7);(85:667.25);(87:682.95);(90:706.5);(92:722.2);(95:745.75);(100:785.0);(105:824.25);(110:863.5);(115:902.75);(120:942.0);(125:981.25);(130:1020.5);(135:1059.75);(140:1099.0);(145:1138.25);(150:1177.5);(155:1216.75);(160:1256.0)"

        };


        //Old

        public Dictionary<string, PozitionData> linearPozSortament = new Dictionary<string, PozitionData>(); // Сортамент линейных позиций

        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        public Dictionary<string, Dictionary<byte, ArmType>> armSortaments = new Dictionary<string, Dictionary<byte, ArmType>>(); //сортамент арматуры 
        public string armSufixs;

        // Сортамент металлопроката
        public Dictionary<string, Dictionary<string, StellPozData>> steelSortament = new Dictionary<string, Dictionary<string, StellPozData>>();


        private const string triangleData = "У;Уголок L;ГОСТ 8509-93;(20х3,0.88);(25х3,1.12);(25х4,1.45);(30х3,1.36);(30х4,1.78);(35х4,2.09);(35х5,2.57);(40х3,1.84);(40х4,2.42);(40х5,2.97);(45х4,2.74);(45х5,3.38);(50х4,3.06);(50х5,3.77);(50х6,4.47);(60х5,4.57);(60х6,5.42);(60х8,7.09);(65х6,5.91);(65х8,7.73);(70х6,6.38);(70х7,7.38);(75х6,6.85);(75х8,8.99);(80х6,7.34);(80х8,9.63);(80х10,11.9);(90х7,9.61);(90х8,10.9);(90х9,12.2);(90х10,15.0);(100х8,12.2);(100х10,15.0);(100х12,17.8);(120х8,14.7);(120х10,18.2);(120х12,21.6);(125х8,15.3);(125х10,19.0);(125х12,22.6);(150х10,23.0);(150х12,27.3);(150х15,33.8);(180х15,40.9);(180х18,48.6);(200х16,48.5);(200х20,59.9);(200х24,71.1);(250х28,104.0);(250х35,128.0)";
        private const string trianleData1 = "У;Уголок L;ГОСТ 8510-86;(25х16х3,0.91);(30х20х3,1.12);(30х20х4,1.46);(32х20х3,1.17);(32х20х4,1.52);(40х25х3,1.48);(40х25х4,1.94);(40х25х5,2.37);(40х30х4,2.26);(40х30х5,2.46);(45х28х3,1.68);(45х28х4,2.2);(50х32х3,1.9);(50х32х4,2.4);(56х36х4,2.81);(56х36х5,3.46);(63х40х4,3.17);(63х40х5,3.91);(63х40х6,4.63);(63х40х8,6.03);(65х50х5,4.36);(65х50х6,5.18);(65х50х7,5.98);(65х50х8,6.77);(70х45х5,4.39);(75х50х5,4.79);(75х50х6,5.69);(75х50х7,6.57);(75х50х8,7.43);(80х50х5,4.49);(80х50х6,5.92);(80х60х6,6.39);(80х60х7,7.39);(80х60х8,8.37);(90х56х6,6.7);(90х56х8,8.77);(100х63х6,7.53);(100х63х7,8.7);(100х63х8,9.87);(100х63х10,12.14);(100х65х7,8.81);(100х65х8,9.99);(100х65х10,12.3);(110х70х8,10.93);(125х80х7,11.04);(125х80х8,12.58);(125х80х10,15.47);(125х80х12,18.34);(140х90х8,14.13);(140х90х10,17.46);(160х100х9,17.96);(160х100х10,19.85);(160х100х12,23.58);(160х100х14,27.26);(180х100х10,22.2);(180х100х12,26.4);(200х125х11,27.37);(200х125х12,29.74);(200х125х14,34.43);(200х125х16,39.07)";
        private const string shvellerData = "Ш;Швеллер [;ГОСТ 8240-97;(5П,4.84);(8П,7.05);(10П,10.9);(12П,13.3);(14П,15.6);(16П,18.1);(18П,16.3);(20П,18.4);(22П,21.0);(24П,24.0);(27П,27.7);(30П,31.8);(33П,36.5);(36П,53.4);(40П,48.3);(5У,4.84);(8У,7.05);(10У,10.9);(12У,13.3);(14У,15.6);(16У,18.1);(18У,16.3);(20У,18.4);(22У,21.0);(24У,24.0);(27У,27.7);(30У,31.8);(33У,36.5);(36У,53.4);(40У,48.3)";
        private const string dvutavrData = "Д;Двутавр I;ГОСТ 8239-89;(10,9.46);(12,11.5);(14,13.7);(16,15.9);(18,18.4);(20,21.0);(22,24.0);(24,27.3);(27,31.5);(30,36.5);(33,42.2);(36,48.6);(40,57.0);(45,66.5);(50,78.5);(55,92.6);(60,108.0)";
        private List<float> listThickness = new List<float>{0.4f,0.45f,0.5f,0.55f,0.6f,0.63f,0.65f,0.7f,0.75f,0.8f,0.9f,1.0f,1.2f,1.3f,1.4f,1.5f,1.6f,1.8f,2.0f,2.2f,2.5f,2.8f,3.0f,3.2f,3.5f,3.8f,3.9f,4.0f,4.5f,5.0f,5.5f,6.0f,6.5f,7.0f,7.5f,8.0f,8.5f,9.0f,9.5f,10.0f,10.5f,11.0f,11.5f,12.0f,12.5f,13.0f,13.5f,14.0f,14.5f,15.0f,15.5f,16.0f,16.5f,17.0f,17.5f,18.0f,18.5f,19.0f,19.5f,20.0f,20.5f,21.0f,21.5f,22.0f,22.5f,23.0f,23.5f,24.0f,24.5f,25.0f,25.5f,26.0f,27.0f,28.0f,29.0f,30.0f,31.0f,31.0f,34.0f,36.0f,38.0f,40.0f,42.0f,45.0f,48.0f,50.0f,52.0f,55.0f,58.0f,60.0f,62.0f,65.0f,68.0f,70.0f,72.0f,75.0f,78.0f,80.0f,82.0f,85.0f,87.0f,90.0f,92.0f,95.0f,100.0f,105.0f,110.0f,115.0f,120.0f,125.0f,130.0f,135.0f,140.0f,145.0f,150.0f,155.0f,160.0f};
        public Dictionary<string, ArmDetal> vedDetaley = new Dictionary<string, ArmDetal>();  //Ведомость деталей
        public Dictionary<string, KarkasData> karkasList = new Dictionary<string, KarkasData>(); // Список каркасов или закладных деталей
        public static string patternArmPoz = @"^(\d[хx])?[ПГХРXP]?\d{1,2}[гBВв]?\s?(\-|\(L=)\d+(.*шт\.\d*)?"; // Шаблон строки арматурной позиции
        public string projectCode = "10-2024-1-КЖ"; // TODO добавить получение данных из блока глобальных параметров

        public static string patternKarkasPoz = @"^(\d[хx])?[КСKC][\w\W]*\d{1,2}((\-|\(L=)\d+)?(.*шт\.\d*)?";

        //public char[] armGradeLevel = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T'};// Порядок сортировки гнутых арматурных позиций

        // Сортамент
        public AcadDatabase(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed)
        {
            // Создание сортамента из данных в программе
            foreach(string aa in PozParameters)
            {
                sortament.AddPozitionData(aa);
            }
            // TODO Добавить добавление позиций в сортамент из чертежа

            this.sortament.PrintData(ed); // TEST Тестовая печать данных



            // Ведомость деталей
            Dictionary<string, List<string>> vedDetaleyString = Functions.Functions.SelectAllBlocksByPattern(acTrans, acDoc, acCurDb, ed, "^[ПГХРXP]?\\d{1,2}[гвВГ]?-\\d*"); //Ведомость деталей (Строки)
            foreach (KeyValuePair<string, List<string>> vd in vedDetaleyString)
            {

                if (uint.TryParse(vd.Value[0], out uint len))
                {

                    this.vedDetaleyList.AddDetal(vd.Key, new uint[] { len }, this.sortament);

                }


                //armdetal armdet = armdetal.create(vd.key, vd.value[0], this.armsortaments);
                //if (armdet != null)
                //{
                //    if (!veddetaley.containskey(vd.key))
                //    {
                //        veddetaley.add(vd.key, armdet);
                //    }
                //}
            }
            //this.vedDetaleyList.PrintData(ed);// TEST Тестовая печать данных
            // end Ведомость деталей

            // Сортамент арматуры
            Dictionary<string, string> armStandartDict = Functions.Functions.SelectDataBlocks(acTrans, acDoc, acCurDb, ed, "Параметры_арматуры"); // Словарь значений атрибутов блока "Параметры_арматуры". Словарь вида {Имя атрибута: Значение атрибута}
            this.armSortaments = CreateArmSortament(armStandartDict);
            //this.armSufixs = armSortaments.Keys.ToList();
            this.armSufixs = string.Join("", armSortaments.Keys.ToList());
            // end Сортамент арматуры

            // Сортамент металопроката

            this.steelSortament = CreateSteelSortament(new List<string>() { triangleData , trianleData1, shvellerData , dvutavrData });




            // Список каркасов
            List<BlockReference> listBlocksKarkas = Functions.Functions.SelectDataBlocksByName(acTrans, acDoc, acCurDb, ed, "Каркас");

            foreach (BlockReference blockRef in listBlocksKarkas)
            {

                if (blockRef != null)
                {
                    Dictionary<string, string> blockAtrs = Functions.Functions.ReadBlockAtr(acTrans, blockRef);
                    //TEST
                    //foreach(KeyValuePair<string, string> vd in blockAtrs)
                    //{
                    //    ed.WriteMessage($"***  {vd.Key}   {vd.Value}");
                    //}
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
                                string armdata = "";
                                foreach(Armatura arm in this.karkasList[karkas.Marka].ArmList)
                                {
                                    armdata += "Марка: "+arm.Marka + " Длина: "+ arm.Length +"\n ";
                                }

                                string armdata1 = "";
                                foreach (Armatura arm in karkas.ArmList)
                                {
                                    armdata1 += "Марка: " + arm.Marka + " Длина: " + arm.Length + "\n ";
                                }

                                int answer = Messages.ThreeButtonDialog.Show($"В списке каркасов уже есть каркас с маркой {this.karkasList[karkas.Marka].Marka}\nДанные имеющегося каркаса:\n Обозначение {this.karkasList[karkas.Marka].Oboznachenie}\n Входящие позиции :\n {armdata} \n\nДанные нового каркаса:\n Обозначение {karkas.Oboznachenie}\n Входящие позиции :\n {armdata1} \n\n ", "Марки в блоках каркасов дублируются","Объединить данные марок","Оставить старую","Заменить");
                                //TODO добавить отработку нажатий кнопок
                                switch (answer)
                                {
                                    case 0:
                                        // Объединить данные Добавление арматурынх позиций в каркас;

                                        this.karkasList[karkas.Marka] += karkas;
                                        
                                        break;
                                    case 1:
                                        // Оставить исходный вариант
                                        break;
                                    case 2:
                                        // Заменить данные на новые
                                        this.karkasList[karkas.Marka] = karkas;
                                        break;
                                    case -1:
                                        // Оставить исходный вариант
                                        break;
                                }
                               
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

        private Dictionary<string, Dictionary<string, StellPozData>> CreateSteelSortament(List<string> steelDataList)
        ///
        /// Функция распознает строки значений списка с данными  вида 
        /// "У;Уголок L;ГОСТ 8509-93;(20х3,0.88);(25х3,1.12);(25х4,1.45);(30х3,1.36)";
        /// и возвращает словарь вида {<суфикс>: {<марка>: StellPozData}}
        /// 
        {
            Dictionary<string, Dictionary<string, StellPozData>> rezult = new Dictionary<string, Dictionary<string, StellPozData>>();
            foreach (string stellData in steelDataList)
            {
                Dictionary<string, StellPozData> stellPoz = new Dictionary<string, StellPozData>();
                string[] stellDataList = stellData.Split(';'); // список данных

                if (stellDataList.Length > 3)
                {
                    List<string> steelMarkList = new List<string>(stellDataList);
                    string sufix = steelMarkList[0]; // Суфикс
                    string steelName = steelMarkList[1]; // Наименование
                    string standart = steelMarkList[2]; // Стандарт
                    if (steelName == "")
                    {

                        Messages.Message.MessageBoxNoExit($"В строке {stellData} не задан параметр Наименование.\n Данный вид проката не будет добавлен в сортамент. \nНеобходимо указать непустую строку (например Уголок L). Данный вид проката не буден добавлен в сортамент.", "Атрибуты блока \"Параметры_стальных_элементов\" заданы неверно!");
                        continue; //Если наименование незаполнено то этот вид проката не добавляется
                    }

                    if (standart == "")
                    { //Если стандарт незаполнены то этот вид проката не добавляется
                        Messages.Message.MessageBoxNoExit($"В строке {stellData} не задан параметр Standart.\n Данный вид проката не будет добавлен в сортамент. \nНеобходимо указать непустую строку (например ГОСТ 30240-2016). Данный вид проката не буден добавлен в сортамент.", "Атрибуты блока \"Параметры_стальных_элементов\" заданы неверно!");
                        continue;
                    }

                    steelMarkList.RemoveRange(0, 3);
                    foreach (string steelMark in steelMarkList)
                    {
                        string[] steelMarkMassa = steelMark.Split(',');
                        if (steelMarkMassa.Length == 2)
                        {
                            string marka = steelMarkMassa[0].Trim(new char[] { '(', ')', ' ' });
                            string massa = steelMarkMassa[1].Trim(new char[] { '(', ')', ' ' });

                            StellPozData steelPoz1 = StellPozData.Create(marka, sufix, standart, steelName, massa);
                            if (steelPoz1 != null)
                            {
                                stellPoz.Add(marka, steelPoz1);
                            }
                            else
                            {
                                Messages.Message.MessageBoxNoExit($"Неудалось создать профиль {marka} в сортаменте стальных конструкций. Неверные исходные данные. Возможно неверно указата масса. Необходимо указать дробное число с разделительной точкой", "Ошибка в блоке \"Параметры_стальных_элементов\" ");
                                continue;
                            }

                        }
                        else
                        {
                            Messages.Message.MessageBoxNoExit($"В строке {steelMark} сортамента стальных конструкций в скобках должно быть два параметра, разделенные запятой. В данной строке {steelMarkMassa.Length} параметра. \n Данная позиция не будет добавлена в сортамент", "Ошибка в блоке \"Параметры_стальных_элементов\" ");
                            continue;
                        }

                        if (rezult.ContainsKey(sufix))
                        {

                            rezult[sufix] = Functions.Functions.ConcatSortament(rezult[sufix], stellPoz);
                        }
                        else
                        {
                            rezult.Add(sufix, stellPoz);
                        }

                    }
                }

                else
                {
                    Messages.Message.MessageBoxNoExit($"В строке данных {stellData} в блоке \"Параметры_стальных_элементов\" отсутствуют необходимые данные (В строке менее четырех параметров)\n Данный вид проката не будет добавлен в базу данных/n ", "Ошибка в блоке \"Параметры_арматуры\" ");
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
            vedDetaleyList.PrintData(ed);

            //ed.WriteMessage($"\n\nВедомость деталей :");

            //foreach (KeyValuePair<string, ArmDetal> detal in vedDetaley)
            //{
            //    ed.WriteMessage($"\nМарка: {detal.Key}, Диаметр {detal.Value.ArmType.Diametr}, Длинна: {detal.Value.Length}  Масса: {detal.Value.Massa}  Класс {detal.Value.ArmType.Klass}, Стандарт {detal.Value.ArmType.Standart} IsVedDet {detal.Value.IsVedomostDetaley}");
            //}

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









