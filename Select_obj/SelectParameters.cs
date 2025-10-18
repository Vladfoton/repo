using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Select_obj;
using Select_obj.Utils;
using System.Collections;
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
                AcadDatabase db = new AcadDatabase(acTrans, acDoc, acCurDb, ed); // База данных

                List<ObjectId> objectIdList = Functions.Functions.SelectBySelFrameAndFilter(acTrans, acDoc, acCurDb, ed, "INSERT", "parameters");//выбор объектов блок с именем "parameters"
                foreach (ObjectId acSSObjId in objectIdList)
                {
                    if (acSSObjId == null)
                    {
                        continue;
                    }
                    else
                    {
                        BlockReference blockRef = acTrans.GetObject(acSSObjId, OpenMode.ForRead) as BlockReference;
                        propertyList.Add(new Property(blockRef, acTrans, acDoc, acCurDb, db));
                    }

                }
                foreach (Property obj in propertyList)
                {
                    ed.WriteMessage($"\n\nObject: {obj.ConstrName}");

                    foreach (Armatura armData in obj.ArmPozitionsList.Values)
                    {
                        armData.PrintData(ed);
                    }
                }


                db.PrintData(ed); // Тестовая печать данных базы данных

                acTrans.Commit();
            }



        }




    }

}





