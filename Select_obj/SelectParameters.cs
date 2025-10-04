using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Select_obj;
using Select_obj.Utils;
using System.Collections.Generic;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;




namespace Select_Parameters
{
    public class SelParameters
    ///
    // Командный класс выбора в autocade блоков "parameters" и
    // чтение и обработка данных в них вызов команды в 
    // командной строке autocad: "SelParameters"
    ///

    {
        [CommandMethod("SelParameters")]
        public void ComandSelParameters()
        {
            Document acDoc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (acDoc == null)
                return;
            Database acCurDb = acDoc.Database;
            Editor ed = acDoc.Editor;
            List<Property> propertyList = new List<Property>();



            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();
                List<ObjectId> objectIdList = Functions.Functions.SelectBySelFrameAndFilter(acTrans, acDoc, acCurDb, ed, "INSERT", "parameters");//выбор объектов блок с именем "parameters"
                foreach (ObjectId acSSObjId in objectIdList)
                {
                    if (acSSObjId == null) continue;
                    {
                        BlockReference blockRef = acTrans.GetObject(acSSObjId, OpenMode.ForRead) as BlockReference;

                        propertyList.Add(new Property(blockRef, acTrans, acDoc, acCurDb));

                    }
                }
                foreach (Property obj in propertyList)
                {
                    ed.WriteMessage($"\n\nObject: {obj.ConstrName}");

                    foreach (ObjectId objId in obj.listOfLeadersAndBlocks)
                    {
                        ed.WriteMessage($"\nObjectClass.Name: {objId.ObjectClass.Name}");
                    }
                }

                AcadDatabase db = new AcadDatabase(acTrans,acDoc,acCurDb,ed); // Словарь вида Dictionary<string, Dictionary<byte, ArmType>>
                db.PrintData(ed); // Тестовая печать данных базы данных

                //List<string> aaa = Functions.Functions.SelectDataBlocks(acTrans, acDoc, acCurDb, ed, "Параметры_арматуры");

                //if(aaa!=null && aaa.Count > 0 )
                //    ed.WriteMessage($"\nLen {aaa.Count}   Block[0]  {aaa[0]}");
                //    ed.WriteMessage($"\nLen {aaa.Count}   Block[1]  {aaa[1]}");
                //    ed.WriteMessage($"\nLen {aaa.Count}   Block[2]  {aaa[2]}");

                acTrans.Commit();
            }

            //DatabaseProject database = new DatabaseProject();
            //foreach( KeyValuePair<string, Dictionary < byte, ArmType >> pair in database.armSortament)
            //{
            //    string sufix = pair.Key;
            //    Dictionary<byte, ArmType> arm = pair.Value;
            //    foreach(KeyValuePair<byte, ArmType> pair1 in arm)
            //    {
            //        byte diametr = pair1.Key;
            //        string klass = pair1.Value.Klass;
            //        string standart = pair1.Value.Standart;
            //        byte diametr1 = pair1.Value.Diametr;
            //        float massa = pair1.Value.Massa1m;
            //        ed.WriteMessage($"\nSufix: {sufix}  Диаметр {diametr1}  Класс {klass}  Стандарт {standart} масса 1п.м. {massa}");

            //    }
            //}

            //List<string> aaa = Functions.Functions.SelectDataBlocks(acDoc, acCurDb, ed, "Параметры_арматуры");
            //ed.WriteMessage($"\nLen {aaa.Count}   Block[0]  {aaa[0]}");
            //ed.WriteMessage($"\nLen {aaa.Count}   Block[1]  {aaa[1]}");
            //ed.WriteMessage($"\nLen {aaa.Count}   Block[2]  {aaa[2]}");





        }


    }

}





