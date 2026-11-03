using Microinvest1cData.Data;
using Microinvest1cData.Egais;
using Microinvest1cData.Forms;
using Microinvest1cData.MSSQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Microinvest1cData
{
    public partial class Form1 : Form
    {
        private DaoController controller;
        private Settings settings;
        public Form1()
        {
            InitializeComponent();
            labelUpdate.Text = "";
            if (File.Exists("settings.xml"))
            {
                InitSettings();
            }
            else
            {
                settings = new Settings
                {
                    Base = "",
                    Login = "",
                    Server = "",
                    Passwords = ""
                };
            }
        }
        private void InitSettings()
        {
            var document = XDocument.Load("settings.xml");
            var root = document.Root.Element("Set");
            settings = new Settings
            {
                Base = root.Attribute("Base").Value,
                Server = root.Attribute("server").Value,
                Login = root.Attribute("login").Value,
                Passwords = root.Attribute("Passwords").Value
            };
            controller = new DaoController(settings);
        }

        private void настройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormSettings(settings);
            form.ShowDialog();
            InitSettings();
        }

        private void buttonGoods_Click(object sender, EventArgs e)
        {

            controller.GetLengthZCountG();
            var thread1 = new Thread(LoadData);
            var thread2 = new Thread(UpdateLabel);
            thread1.Start();
            thread2.Start();

        }
        private void UpdateLabel()
        {
            var lengt = controller.GetLength();
            while (controller.GetUpdateFlag())
            {
               
                var count = controller.GetCount();
                this.Invoke((MethodInvoker)delegate
                {
                    labelUpdate.Text = "Загружено " + count + " данных из "+lengt;
                });
               // System.Threading.Thread.Sleep(5000);
            }
            
        }
        private void LoadData()
        {
            controller.SetGroups();
            controller.GetGoods();
            controller.GetObjects();
            controller.SetPartners();
            controller.GetPrice();
            controller.SetStore();

            this.Invoke((MethodInvoker)delegate
            {
                MessageBox.Show("Загрузка завершена");
            });
            controller.SetFlag();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {

        }

        private void LoadStore()
        {
            controller.DeleteOldDate();

            controller.GetPrice();
            controller.SetStore();
            var list = controller.GetSqlitecontroller().GetGoodsAlko();
            var i = 0;
           foreach(Goods g in list)
            {
                controller.GetPrice(g.MID);
                controller.SetStore(g.MID);
                this.Invoke((MethodInvoker)delegate
                {
                    labelUpdate.Text = "Загружено " + i + " данных из " + list.Count;
                });
                i++;
            }

            this.Invoke((MethodInvoker)delegate
            {
                MessageBox.Show("Загрузка завершена");
            });
            controller.SetFlag();
        }
        private void LoadStore1()
        {
            controller.DeleteOldDate();
        
            /*controller.GetPrice();
            controller.SetStore();*/
            var list = controller.GetSqlitecontroller().GetGoods();
            var i = 0;
            foreach (Goods g in list)
            {
                controller.GetPrice(g.MID);
                controller.SetStore(g.MID);
                this.Invoke((MethodInvoker)delegate
                {
                    labelUpdate.Text = "Загружено " + i + " данных из " + list.Count;
                });
                i++;
            }

            this.Invoke((MethodInvoker)delegate
            {
                MessageBox.Show("Загрузка завершена");
            });
            controller.SetFlag();
        }

        private  void button1_Click(object sender, EventArgs e)
        {
            controller.GetLengthZCount();
             var thread1 = new Thread(LoadStore1);
             var thread2 = new Thread(UpdateLabel);
             thread1.Start();
             thread2.Start();
            

        }

        private void labelUpdate_Click(object sender, EventArgs e)
        {

        }

        private void пробШтрихкодыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var forms = new FormBadBarcodes(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void товарыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var forms = new FormGoods(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void buttonUpload_Click(object sender, EventArgs e)
        {
            if (saveFileXml.ShowDialog() == DialogResult.OK)
            {
                var XmlWrite = new XMLWrite(controller.GetSqlitecontroller());
                XmlWrite.CreateDocument(saveFileXml.FileName);
                /* var exel = new ExelWriter(controller.GetSqlitecontroller());
                 exel.CreateFile();*/
                MessageBox.Show("Выгружено");
            }
        
        }

        private void buttonExel_Click(object sender, EventArgs e)
        {
            var exel = new ExelWriter(controller.GetSqlitecontroller());
            exel.CreateFilePriceObj();
            exel.CreateFileStoreObj();
            MessageBox.Show("Выгружено");
        }

        private void дублирующиеКодыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var forms = new FormDoubCode(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void нечисловыеКодыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if(MessageBox.Show("Хотите исправить кода", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                var list = controller.GetSqlitecontroller().GetIdIsNumerik();
                foreach (int i in list)
                {
                    var cod = controller.GetSqlitecontroller().GetMaxCode() + 1;
                    controller.GetSqlitecontroller().UpdateCode(cod.ToString(), i);
                }
                MessageBox.Show("Исправлено");
            }
            
        }

        private void удалениеВесовыхШтрихкодовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Хотите удалить весовые коды", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                controller.GetSqlitecontroller().DeleteweightBarcode();
                MessageBox.Show("Выполнено");
            }
        }

        private void проверкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var forms = new FormAnaliz(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void buttonEgais_Click(object sender, EventArgs e)
        {
            /*if (openFileXMl.ShowDialog() == DialogResult.OK)
            {
                var ReadXML = new ReadXML(controller.GetSqlitecontroller());
                ReadXML.ReadXMLFile(openFileXMl.FileName);
                MessageBox.Show("Загрузка завешина");

            }*/
            var forms = new FormQueryRest(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void buttonLinksButton_Click(object sender, EventArgs e)
        {
            var list = controller.GetSqlitecontroller().GetProduct();
            foreach (Product p in list)
            {
                controller.GetGoods(p.AlcCode, p.UUID);
            }
            var list1 = controller.GetSqlitecontroller().GetGoodsAlko();
          foreach(Goods g in list1) { 
                controller.GetPrice(g.MID);
                controller.SetStore(g.MID);
            }
            MessageBox.Show("Закочено");

        }

        private void buttonVig_Click(object sender, EventArgs e)
        {
            var list = controller.GetAlcocode();
            foreach (String s in list)
            {
                var product = new Product
                {
                    AlcCode = s,
                    UUID = Guid.NewGuid().ToString()
                };
                controller.GetSqlitecontroller().SetProduct(product);
            }


           // var write = new XMLWrite(controller.GetSqlitecontroller());
            //write.CreateAlkoFile(list);
        }

        private void buttonSettingsUITM_Click(object sender, EventArgs e)
        {
            var forms = new SettingsUtmForm(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void buttonSendForm2_Click(object sender, EventArgs e)
        {
            var forms = new FormForm2(controller.GetSqlitecontroller());
            forms.ShowDialog();
        }

        private void buttSendExiseMicroinves_Click(object sender, EventArgs e)
        {
            controller.GetEgaisExcise();
            MessageBox.Show("Выполнено");
        }

        private void buttonLInk_Click(object sender, EventArgs e)
        {
            var product = controller.GetSqlitecontroller().GetProduct2();
            foreach(Product pr in product)
            {
                var barcode = controller.GetBarocdeAlkocod(pr.AlcCode);
                var uuidg = controller.GetSqlitecontroller().GetUUidBarcode(barcode);
                controller.GetSqlitecontroller().DeleteGoods(pr.UUID);
                controller.GetSqlitecontroller().UpdateLinkAlko(uuidg, pr.UUID);
            }
            MessageBox.Show("Выполнено");
        }

        private void единицыИзмеренийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormMeasure(controller.GetSqlitecontroller());
            form.ShowDialog();
        }

        private void buttonSendR1_Click(object sender, EventArgs e)
        {
            var form = new FormR1(controller.GetSqlitecontroller());
            form.ShowDialog();
        }

        private void buttonFille_Click(object sender, EventArgs e)
        {
           if (openFileXMl.ShowDialog() == DialogResult.OK)
           {
               var ReadXML = new ReadXML(controller.GetSqlitecontroller());
               ReadXML.ReadXMLFile(openFileXMl.FileName);
               MessageBox.Show("Загрузка завешина");

           }
        }
    }
}
