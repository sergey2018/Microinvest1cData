using Microinvest1cData.Data;
using Microinvest1cData.Egais;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microinvest1cData
{
   public  class Sqlitecontroller
    {
        //private String ConnectionString = "";
        private SQLiteConnection sqliteConnection;
        private SettingsUtm settingsUTM;
        //private bool flag;
        public Sqlitecontroller()
        {
            if (!File.Exists(@"microinvest.db")) // если базы данных нету, то...
            {
                CreateBase();
            }
            else
            {
                sqliteConnection = new SQLiteConnection("Data Source=microinvest.db;Version=3;");
                CreateTable();
            }
        }
        public SettingsUtm SettingsUtm()
        {
            return settingsUTM;
        }
        private void CreateBase()
        {
            SQLiteConnection.CreateFile(@"microinvest.db");
            sqliteConnection = new SQLiteConnection("Data Source=microinvest.db;Version=3;");
            //flag = true;
            CreateTable();
        }
        private void Open()
        {

            sqliteConnection.Open();
        }

        private void Close()
        {
            sqliteConnection.Close();
        }

        public void SetGoods(Goods goods)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "INSERT INTO Goods (mid,uuid,Code,name,Name2,Groupid,type,mark,Measure,Catalog) VALUES(@id,@uuid,@code,@name,@name2,@groupid,@type,@mark,@measure,@catalog)"
            };
            command.Parameters.AddWithValue("@id", goods.MID);
            command.Parameters.AddWithValue("@uuid", goods.UUid);
            command.Parameters.AddWithValue("@code", goods.Code);
            command.Parameters.AddWithValue("@name", goods.Name);
            command.Parameters.AddWithValue("@name2", goods.Name2);
            command.Parameters.AddWithValue("@groupid", goods.Groupid);
            command.Parameters.AddWithValue("@type", goods.Type);
            command.Parameters.AddWithValue("@mark", goods.Mark);
            command.Parameters.AddWithValue("@catalog", goods.Catalog);
            command.Parameters.AddWithValue("@measure", goods.Measure);
            command.Parameters.AddWithValue("@catalog2", goods.Catalog2);
            SqlNotQuery(command);
            Close();
        }
        public long GetMaxCode()
        {
            long code = 0;
            Open();
            var command = new SQLiteCommand { CommandText = "Select Max(Cast(code as INTEGER))as 'code' from Goods" };
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    code = long.Parse(reader["code"].ToString());
                }
            }
            Close();
            return code;
        }

        public List<Objects> GetObjects()
        {
            var list = new List<Objects>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Objects"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var Obj = new Objects
                    {
                        Name = reader["name"].ToString(),
                        ID = int.Parse(reader["mid"].ToString()),
                        TypePrice = int.Parse(reader["typePrice"].ToString()),
                        UUID = reader["UUID"].ToString()
                    };
                    list.Add(Obj);
                }
            }
            Close();

            return list;
        }
        public void DeleteFormAB()
        {
            Open();
            var command = new SQLiteCommand { CommandText = "Delete From FormAB" };
            SqlNotQuery(command);
            Close();
        }

        public void UpdateCodeFirst(long code)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText="Update Goods set Code=@code where code='1'"
            };
            command.Parameters.AddWithValue("@code", code);
            SqlNotQuery(command);
            Close();

        }

        public bool isBarcode(String Barcode)
        {
            var command = new SQLiteCommand { CommandText = "Select Barcode from Barcodes where Barcode=@bar" };
            command.Parameters.AddWithValue("@bar", Barcode);
            using(var reader = DataReader(command))
            {
                return reader.HasRows;
            }
        }
        public List<String> GetGroupsCode(int lenthCode)
        {
            Open();
            var list = new List<String>();
            var command = new SQLiteCommand { CommandText = "Select code from GoodsGroups where length(code)=@code" };
            command.Parameters.AddWithValue("@code", lenthCode);
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var str = reader["code"].ToString();
                    list.Add(str);
                }
            }
            Close();
            return list;
        }

        public String GetUUID(String code)
        {
            Open();
            var uuid = "";
            var command = new SQLiteCommand { CommandText = "Select uuid from GoodsGroups where code=@code" };
            command.Parameters.AddWithValue("@code", code);
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    uuid = reader["uuid"].ToString();
                    
                }
            }
            Close();
            return uuid;
        }

        private int IsAkcocode(String alkocode)
        {
            
            var comand = new SQLiteCommand { CommandText = "Select id as 'alko' from Product where AlcoCode=@alco" };
            comand.Parameters.AddWithValue("@alco", alkocode);
            var count = 0;
            using (var reader = DataReader(comand))
            {
                
                while (reader.Read())
                {
                    if (reader["alko"].ToString() != "")
                    {
                        count = int.Parse(reader["alko"].ToString());
                    }
                    else
                    {
                        count = 0;
                    }
                }
            }
            return count;
        }


        public void UpdateSettings(SettingsUtm utm)
        {
            Open();
            var command = new SQLiteCommand { CommandText = "UPDATE Settings set URL=@url, Port=@port, FSRAR=@fsrar where id=@id" };
            command.Parameters.AddWithValue("@url", utm.Url);
            command.Parameters.AddWithValue("@port", utm.Port);
            command.Parameters.AddWithValue("@fsrar", utm.Fsrar);
            command.Parameters.AddWithValue("@id", utm.Id);
            SqlNotQuery(command);
            Close();
        }

        public void CreateSettingsUTM()
        {
            Open();
            SqlNotQuery(new SQLiteCommand { CommandText = "INSERT INTO Settings (URL,Port,FSRAR) VALUES('localhost','8080','000000000000')" });
            Close();
            
        }

        public void initSettigs()
        {
            if (isSettingsUTM() == 0)
            {
                CreateSettingsUTM();
            }
            UpdateSettings();
        }


        public void UpdateSettings()
        {
            Open();
            var reader = DataReader(new SQLiteCommand { CommandText = "Select * from Settings" });
            while (reader.Read())
            {

                settingsUTM = new SettingsUtm();
                settingsUTM.Url = reader["URL"].ToString();
                settingsUTM.Port = reader["Port"].ToString();
                settingsUTM.Fsrar = reader["FSRAR"].ToString();
                settingsUTM.Id = int.Parse(reader["id"].ToString());
            }
           Close();
        }
        public void SetStore(Store store)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText= "Insert Into Store(mId,objid,qtty) VALUES(@id,@objid,@qtty)"
            };
            command.Parameters.AddWithValue("@id", store.mId);
            command.Parameters.AddWithValue("@objid", store.mObjId);
            command.Parameters.AddWithValue("@qtty", store.Qtty);
            SqlNotQuery(command);
            Close();
        }
        public void SetPartners(Partners p)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText= "INSERT INTO Partnerts(mid,uuid,company,inn,kpp,type,CardNuber,Groupid) VALUES(@id,@uuid,@company,@inn,@kpp,@type,@CardNuber,@Groupid)"
            };
            command.Parameters.AddWithValue("@id", p.mID);
            command.Parameters.AddWithValue("@uuid", p.UUID);
            command.Parameters.AddWithValue("@company", p.Company);
            command.Parameters.AddWithValue("@inn", p.INN);
            command.Parameters.AddWithValue("@kpp", p.KPP);
            command.Parameters.AddWithValue("@type", p.type);
            command.Parameters.AddWithValue("@CardNuber", p.cartNubper);
            command.Parameters.AddWithValue("@Groupid", p.Groupid);
            SqlNotQuery(command);
            Close();
        }

        public void SetBarcode(int id,String BarCode,int measure,String uuid)
        {
            Open();
            if (!isBarcode(BarCode))
            {
                var command = new SQLiteCommand{ CommandText= "Insert INTO Barcodes (mId,Barcode,measure,UUId) VALUES(@id,@barcode,@measure,@UUID)" };
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@barcode", BarCode);
                command.Parameters.AddWithValue("@measure", measure);
                command.Parameters.AddWithValue("@UUID", uuid);
                SqlNotQuery(command);
            }
            Close();
        }
        public void SetBarcode3(int id, String BarCode, int measure)
        {
            Open();

                var command = new SQLiteCommand { CommandText = "Insert INTO Barcodes3 (mId,Barcode,measure) VALUES(@id,@barcode,@measure)" };
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@barcode", BarCode);
                command.Parameters.AddWithValue("@measure", measure);
                SqlNotQuery(command);
   
            Close();
        }
        public List<AktPrice> aktPrices(int type)
        {
            Open();
            var list = new List<AktPrice>();
            var command = new SQLiteCommand
            {
                CommandText = "Select g.name,g.code,(Select p.Price from Prices p where p.mid=g.mid and p.type=@typ) as 'price' from Goods g where price>0 order by g.name"
            };
            command.Parameters.AddWithValue("@typ",type + 1);
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var akt = new AktPrice
                    {
                        Name = reader["Name"].ToString(),
                        Code = reader["Code"].ToString(),
                        Price = double.Parse(reader["price"].ToString())
                    };
                    list.Add(akt);
                }
            }
            Close();
            return list;
        }
        public List<StoreExel> aktStore(int id,int type)
        {
            Open();
            var list = new List<StoreExel>();
            var command = new SQLiteCommand
            {
                CommandText = "Select g.name,g.code,(Select s.qtty from Store s where s.mid=g.mid and objid=@obj) as 'qtty',(select p.Price from Prices p where p.mid=g.mid " +
                "and type=@typ)as 'priceOut',(select p.Price from Prices p where p.mid=g.mid and type=0)as 'pricein' from Goods g where qtty<>0"
            };
            command.Parameters.AddWithValue("@obj", id);
            command.Parameters.AddWithValue("@typ", type+1);
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var Stex = new StoreExel
                    {
                        Name = reader["Name"].ToString(),
                        Code = reader["Code"].ToString(),
                        Qtty = double.Parse(reader["qtty"].ToString()),
                        PriceIn= double.Parse(reader["pricein"].ToString()),
                        PriceOut = double.Parse(reader["priceOut"].ToString()),
                    };
                    Stex.PriceInSum = Stex.Qtty * Stex.PriceIn;
                    Stex.PriceOutSum = Stex.Qtty * Stex.PriceOut;
                    list.Add(Stex);
                }
            }
            Close();
            return list;
        }


        public List<Groups> GetGroups()
        {
            Open();
            var list = new List<Groups>();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Goodsgroups"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var group = new Groups
                    {
                        UUid = reader["uuid"].ToString(),
                        Name = reader["name"].ToString(),
                        MId = int.Parse(reader["mid"].ToString()),
                        PaerntUUid = reader["ruuid"].ToString(),
                        Code = reader["code"].ToString()
                    };
                    list.Add(group);
                }
            }
            Close();
            return list;
        }

        public void InsertGorups(Groups groups)
        {
            Open();
            var command = new SQLiteCommand { CommandText = "INSERT INTO GoodsGroups(mID,Name,code,uuid,ruuid) VALUES(@id,@name,@code,@uuid,@ruuid)" };
            command.Parameters.AddWithValue("@id", groups.MId);
            command.Parameters.AddWithValue("@name", groups.Name);
            command.Parameters.AddWithValue("@code", groups.Code);
            command.Parameters.AddWithValue("@uuid", groups.UUid);
            command.Parameters.AddWithValue("@ruuid", groups.PaerntUUid);
            SqlNotQuery(command);
            Close();
        }
        public void UpdateMeasure(String measure)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Update Goods set measure='шт' where measure=@measure"
            };
            command.Parameters.AddWithValue("@measure", measure);
            SqlNotQuery(command);
            Close();
        }
        public string getGroupUUID(int id)
        {
            Open();
            var uuid = "";
            var command = new SQLiteCommand { CommandText = "Select uuid from GoodsGroups where mid=@id" };
            command.Parameters.AddWithValue("@id", id);
            using(var reader = DataReader(command))
            {
                reader.Read();
                uuid = reader["uuid"].ToString();
            }
            Close();
            return uuid;
        }

        public List<Goods> GetGoods()
        {
            var list = new List<Goods>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Goods"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var good = new Goods
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        MID = int.Parse(reader["MID"].ToString()),
                        Mark = int.Parse(reader["mark"].ToString()),
                        Groupid = int.Parse(reader["Groupid"].ToString()),
                        Type  = int.Parse(reader["type"].ToString()),
                        Name = reader["name"].ToString(),
                        Name2 = reader["name2"].ToString(),
                        Code = reader["code"].ToString(),
                        Catalog = reader["catalog"].ToString(),
                        UUid = reader["uuid"].ToString(),
                        Catalog2 = reader["catalog2"].ToString(),
                        Measure = reader["Measure"].ToString()
                    };
                    list.Add(good);
                }
            }

            Close();
            return list;
        }
        public List<Goods> GetGoodsAlko()
        {
            var list = new List<Goods>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Goods where uuid in (Select guuid from LinkGoodsProduct)"
            };
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var good = new Goods
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        MID = int.Parse(reader["MID"].ToString()),
                        Mark = int.Parse(reader["mark"].ToString()),
                        Groupid = int.Parse(reader["Groupid"].ToString()),
                        Type = int.Parse(reader["type"].ToString()),
                        Name = reader["name"].ToString(),
                        Name2 = reader["name2"].ToString(),
                        Code = reader["code"].ToString(),
                        Catalog = reader["catalog"].ToString(),
                        UUid = reader["uuid"].ToString(),
                        Measure = reader["Measure"].ToString()
                    };
                    list.Add(good);
                }
            }

            Close();
            return list;
        }
        public List<Producer> GetProducers()
        {
            var list = new List<Producer>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText="Select * from Producer"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var producer = new Producer
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        FullName = reader["FullName"].ToString(),
                        ShortName = reader["ShortName"].ToString(),
                        Inn = reader["INN"].ToString(),
                        Kpp = reader["KPP"].ToString(),
                        ClientRegid = reader["ClientRegID"].ToString(),
                        UUID = reader["uuid"].ToString()
                    };

                    producer.Address.Description = reader["Address"].ToString();
                    producer.Address.Country = reader["Coutry"].ToString();
                    list.Add(producer);
                }
            }
            Close();
            return list;
        }
        public List<LinkEgais> GetEgais()
        {
            var list = new List<LinkEgais>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText= "Select * from LinkGoodsProduct"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var LinkEgais = new LinkEgais
                    {
                        GUUID = reader["guuid"].ToString(),
                       PUUD = reader["puuid"].ToString()
                    };
                    list.Add(LinkEgais);
                }
            }
            Close();
            return list;
        }
        public List<Goods> GetDoubleCode()
        {
            var list = new List<Goods>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select *  from IsDoubleCode order by code"
            };
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var good = new Goods
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        MID = int.Parse(reader["MID"].ToString()),
                        Mark = int.Parse(reader["mark"].ToString()),
                        Groupid = int.Parse(reader["Groupid"].ToString()),
                        Type = int.Parse(reader["type"].ToString()),
                        Name = reader["name"].ToString(),
                        Name2 = reader["name2"].ToString(),
                        Code = reader["code"].ToString(),
                        Catalog = reader["catalog"].ToString(),
                        UUid = reader["uuid"].ToString(),
                        Measure = reader["Measure"].ToString()
                    };
                    list.Add(good);
                }
            }

            Close();
            return list;
        }
        public void UpdateCode(String code,int id)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Update Goods set catalog=code, code=@code where id=@id"
            };
            command.Parameters.AddWithValue("@code", code);
            command.Parameters.AddWithValue("@id", id);
            SqlNotQuery(command);

            Close();

        }
        public void SetLinks(String guuid,String puuid)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Insert INTO LinkGoodsProduct(puuid,guuid) VALUES(@puuid, @guuid)"
            };
            command.Parameters.AddWithValue("@puuid", puuid);
            command.Parameters.AddWithValue("@guuid", guuid);
            SqlNotQuery(command);
            Close();
        }
        public List<Product> GetProduct()
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Product"
            };
            var list = new List<Product>();
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var product = new Product
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        UUID = reader["UUID"].ToString(),
                        Name = reader["Name"].ToString(),
                        AlcCode = reader["AlcoCode"].ToString(),
                        Capacity = double.Parse(reader["Capacity"].ToString()),
                        UnitType= reader["UntiType"].ToString(),
                        AlcVolume = double.Parse(reader["AlcVolume"].ToString()),
                        ProductVCode = int.Parse(reader["ProductVCode"].ToString()),
                        ClientRegid = reader["ClientRegIdP"].ToString()

                    };
                    list.Add(product);
                }
            }
            Close();
            return list;
        }
        public List<Product> GetProduct2()
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Product where uuid in (SELECT puuid from LinkGoodsProduct where guuid in (SELECT uuid from Goods where mid not in (Select mid from Barcodes)))"
            };
            var list = new List<Product>();
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var product = new Product
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        UUID = reader["UUID"].ToString(),
                        Name = reader["Name"].ToString(),
                        AlcCode = reader["AlcoCode"].ToString(),
                        Capacity = double.Parse(reader["Capacity"].ToString()),
                        UnitType = reader["UntiType"].ToString(),
                        AlcVolume = double.Parse(reader["AlcVolume"].ToString()),
                        ProductVCode = int.Parse(reader["ProductVCode"].ToString()),
                        ClientRegid = reader["ClientRegIdP"].ToString()

                    };
                    list.Add(product);
                }
            }
            Close();
            return list;
        }
        public String GetUUidBarcode(String barcode)
        {
            Open();
            var uuid = "";
            var command = new SQLiteCommand
            {
                CommandText = "Select uuid from Goods where mid in (Select mid from Barcodes where barcode=@barcode)"
            };
            command.Parameters.AddWithValue("@barcode", barcode);
            using(var reader = DataReader(command))
            {
                reader.Read();
                uuid = reader["uuid"].ToString();
            }
            Close();
            return uuid;
        }

        public void DeleteGoods(String uuid)
        {
            Open();
            SqlNotQuery(new SQLiteCommand { CommandText = "Delete From Prices where mid in (Select mid From Goods where uuid in (Select guuid From LinkGoodsProduct where puuid='" + uuid + "'))" });
            SqlNotQuery(new SQLiteCommand { CommandText = "Delete From Store where mid in (Select mid From Goods where uuid in (Select guuid From LinkGoodsProduct where puuid='" + uuid + "'))" });
            SqlNotQuery(new SQLiteCommand { CommandText = "Delete From Goods where uuid in (Select guuid From LinkGoodsProduct where puuid='" + uuid + "')" });
            Close();
        }

        public void UpdateLinkAlko(String guuid,String puuid)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Update LinkGoodsProduct set guuid=@guuid where puuid=@puuid"
            };
            command.Parameters.AddWithValue("@guuid", guuid);
            command.Parameters.AddWithValue("@puuid", puuid);
            SqlNotQuery(command);

            Close();
        }

        public List<ExelNSI>GetExelNSIs(String Groups)
        {
            var list = new List<ExelNSI>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText= "Select * from ExelNSI where Groups=@group"
            };
            command.Parameters.AddWithValue("@group", Groups);
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var exel = new ExelNSI();
                    exel.Name = reader["Name"].ToString();
                    exel.Code = reader["code"].ToString();
                    exel.Group = reader["Groups"].ToString();
                    exel.Measure = reader["Measure"].ToString();
                    exel.Barcode = reader["Barcode"].ToString();
                    list.Add(exel);
                }
            }
            Close();
            return list;
        }

        public List<Barcodes3> GetBarcodes3()
        {
            Open();
            var list = new List<Barcodes3>();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Barcodes3"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var barcode = new Barcodes3
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        MID = int.Parse(reader["mID"].ToString()),
                        Barcode = reader["Barcode"].ToString()
                        
                    };
                    list.Add(barcode);
                }
            }

            Close();
            return list;
        }
        public List<Barcodes3> GetBarcodes()
        {
            Open();
            var list = new List<Barcodes3>();
            var command = new SQLiteCommand
            {
                CommandText = "Select * from Barcodes"
            };
         //   command.Parameters.AddWithValue("@id", id);
            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var barcode = new Barcodes3
                    {
                        ID = int.Parse(reader["ID"].ToString()),
                        MID = int.Parse(reader["mID"].ToString()),
                        Barcode = reader["Barcode"].ToString(),
                        UUId = reader["uuid"].ToString()
                    };
                    list.Add(barcode);
                }
            }

            Close();
            return list;
        }
        public String GetUUidProducer(String clientregid)
        {
            Open();
            var uuid = "";
            var command = new SQLiteCommand
            {
                CommandText = "select uuid from Producer where ClientRegID=@client"
            };
            command.Parameters.AddWithValue("@client", clientregid);
            using(var reader = DataReader(command))
            {
                reader.Read();
                uuid = reader["uuid"].ToString();
            }
            Close();
            return uuid;
        }
        public void Delete()
        {
            Open();
            SqlNotQuery(new SQLiteCommand { CommandText = "Delete From Store" });
            SqlNotQuery(new SQLiteCommand { CommandText = "Delete From Prices" });
            Close();
        }
        public String GoodsUUid(int id)
        {
            Open();
            var uuid = "";
            var command = new SQLiteCommand { CommandText = "Select uuid from Goods where mid=@id" };
            command.Parameters.AddWithValue("@id", id);
            using (var reader = DataReader(command))
            {
                reader.Read();
                uuid = reader["uuid"].ToString();
            }
            Close();
            return uuid;
        }
       
        public void DeleteBarcodes(int id)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Delete From Barcodes3 where id=@id"
            };
            command.Parameters.AddWithValue("@id", id);
            SqlNotQuery(command);
            Close();
        }
        public void SetPartner(Partners partners)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText= "INSERT INTO Partnerts(mid,uuid,Company,type,inn,kpp,CardNuber) VALUES(@id,@uuid,@company,@type,@inn,@kpp,@card)"
            };
            command.Parameters.AddWithValue("@id", partners.mID);
            command.Parameters.AddWithValue("@uuid", partners.UUID);
            command.Parameters.AddWithValue("@company", partners.Company);
            command.Parameters.AddWithValue("@inn", partners.INN);
            command.Parameters.AddWithValue("@type", partners.type);
            command.Parameters.AddWithValue("@kpp", partners.KPP);
            command.Parameters.AddWithValue("@card", partners.cartNubper);
            SqlNotQuery(command);
            Close();
        }
        public void UIpdateBarcodes(Barcodes3 bar)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Update Barcodes3 set Barcode=@barcode where id=@id"
            };
            command.Parameters.AddWithValue("@id", bar.ID);
            command.Parameters.AddWithValue("@barcode", bar.Barcode);
            SqlNotQuery(command);
            Close();
        }
        public void SetObjects(Objects objects)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "INSERT INTO Objects(mid,name,uuid,typePrice) VALUES(@id,@name,@uuid,@typePrice)"
            };
            command.Parameters.AddWithValue("@id", objects.ID);
            command.Parameters.AddWithValue("@name", objects.Name);
            command.Parameters.AddWithValue("@uuid", objects.UUID);
            command.Parameters.AddWithValue("@typePrice", objects.TypePrice);
            SqlNotQuery(command);
            Close();
        }
        public void setPrice(Price p)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "INSERT INTO Prices (mid,type,Price) VALUES(@id,@type,@price)"
            };
            command.Parameters.AddWithValue("@id", p.MId);
            command.Parameters.AddWithValue("@type", p.Type);
            command.Parameters.AddWithValue("@price", p.Total);
            SqlNotQuery(command);
            Close();
        }
        public void SetProduct(Product product)
        {
            if (product.UUID == "") product.UUID = Guid.NewGuid().ToString();
            Open();
            if (IsAkcocode(product.AlcCode) == 0)
            {
                var command = new SQLiteCommand
                {
                    CommandText = "INSERT into Product(uuid,name,Capacity,UntiType,AlcoCode,AlcVolume,ProductVCode,ClientRegIdP) VALUES(@uuid,@name,@Capacity,@UntiType," +
                    "@AlcoCode,@AlcVolume," +
                    "@ProductVCode,@ClientRegIdP)"
                };
                command.Parameters.AddWithValue("@uuid", product.UUID);
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@Capacity", product.Capacity);
                command.Parameters.AddWithValue("@UntiType", product.UnitType);
                command.Parameters.AddWithValue("@AlcoCode", product.AlcCode);
                command.Parameters.AddWithValue("@AlcVolume", product.AlcVolume);
                command.Parameters.AddWithValue("@ProductVCode", product.ProductVCode);
                command.Parameters.AddWithValue("@ClientRegIdP", product.ClientRegid);
                SqlNotQuery(command);
                
            }
            Close();
            //SetProducer(product.producer);
        }
        public List<Product> GetRestShopsQuery()
        {
            var list = new List<Product>();
            Open();
            var reader = DataReader(new SQLiteCommand { CommandText = "Select * from Product where ClientRegIDP like '0500%' and ClientRegIDI=''" });
            while (reader.Read())
            {
                list.Add(new Product
                {
                    Name = reader["name"].ToString(),
                    AlcCode = reader["AlcoCode"].ToString(),
                    //Code = int.Parse(reader["Code"].ToString()),
                    UnitType = reader["UntiType"].ToString(),
                    AlcVolume = double.Parse(reader["AlcVolume"].ToString()),
                    ProductVCode = int.Parse(reader["ProductVCode"].ToString()),
                    Capacity = double.Parse(reader["Capacity"].ToString()),
                    //ClientRefid = reader["ClientRegIdP"].ToString()

                });
            }
           Close();
            return list;
        }
        public void UpdateImporter(String alcokod, String clientImp)
        {
            var command = new SQLiteCommand { CommandText = "Update Product set ClientRegIdP=@client where AlcoCode=@alco" };
            command.Parameters.AddWithValue("@client", clientImp);
            command.Parameters.AddWithValue("@alco", alcokod);
            Open();
            SqlNotQuery(command);
            Close();
        }
        public void UpdateImporter(Product rest, String clientImp)
        {
            var command = new SQLiteCommand
            {
                CommandText = "Update Product set name=@name,Capacity=@capas,UntiType=@unti,AlcVolume=@aclVol," +
                    "ProductVCode=@product,ClientRegIdP=@clientP where AlcoCode=@alco"
            };

            //command.Parameters.AddWithValue("@code", cont);
            command.Parameters.AddWithValue("@name", rest.Name);
            command.Parameters.AddWithValue("@alco", rest.AlcCode);
            command.Parameters.AddWithValue("@capas", rest.Capacity);
            command.Parameters.AddWithValue("@unti", rest.UnitType);
            command.Parameters.AddWithValue("@aclVol", rest.AlcVolume);
            command.Parameters.AddWithValue("@product", rest.ProductVCode);
            command.Parameters.AddWithValue("@clientP", clientImp);
            //command.Parameters.AddWithValue("@clientI", clientImp);
            Open();
            SqlNotQuery(command);
            Close();
        }
        public List<Product> GetRestShopsQuery1()
        {
            var list = new List<Product>();
            Open();
            var reader = DataReader(new SQLiteCommand { CommandText = "Select * from Product" });
            while (reader.Read())
            {
                list.Add(new Product
                {
                    Name = reader["name"].ToString(),
                    AlcCode = reader["AlcoCode"].ToString(),
                    //Code = int.Parse(reader["Code"].ToString()),
                    UnitType = reader["UntiType"].ToString(),
                    AlcVolume = double.Parse(reader["AlcVolume"].ToString()),
                    ProductVCode = int.Parse(reader["ProductVCode"].ToString()),
                    Capacity = double.Parse(reader["Capacity"].ToString()),
                    ClientRegidP = reader["ClientRegIdP"].ToString()

                });
            }
            Close();
            return list;
        }
        public void SetProducer(Producer producer)
        {
            Open();
            if (IsProducer(producer.ClientRegid) == 0)
            {
                var command = new SQLiteCommand
                {
                    CommandText = "INSERT Into Producer (FullName,uuid,ShortName,inn,Kpp,ClientRegID,Address,Coutry) VALUES(@FullName,@uuid,@ShortName," +
    "@inn,@Kpp,@ClientRegID,@Address,@Coutry)"
                };
                command.Parameters.AddWithValue("@FullName", producer.FullName);
                command.Parameters.AddWithValue("@uuid", producer.UUID);
                command.Parameters.AddWithValue("@ShortName", producer.ShortName);
                command.Parameters.AddWithValue("@inn", producer.Inn);
                command.Parameters.AddWithValue("@Kpp", producer.Kpp);
                command.Parameters.AddWithValue("@ClientRegID", producer.ClientRegid);
                command.Parameters.AddWithValue("@Address", producer.Address.Description);
                command.Parameters.AddWithValue("@Coutry", producer.Address.Country);
                SqlNotQuery(command);
            }
            Close();
        }
        private int IsProducer(String clientRefid)
        {
            var reader = DataReader(new SQLiteCommand { CommandText = "Select id from Producer where ClientRegID='" + clientRefid + "'" });
            var id = 0;
            while (reader.Read())
            {
                if (reader["id"].ToString() != "")
                {
                    id = int.Parse(reader["id"].ToString());
                }
                else
                {
                    id = 0;
                }
            }
            return id;
        }

        public void insertForm2(Form2 form)
        {
            Open();
            var command = new SQLiteCommand { CommandText = "INSERT INTO ReplyForm2Data (uuid,form2,TTNNumber,TTNDate,ShippingDate,Shipper,Consignee," +
                "Product,Quantity)VALUES(@uuid,@form2,@ttnN,strftime('%s',@TTNdate),strftime('%s',@Shipping),@shipper,@consignee,@product,@quantity)"
            };
            command.Parameters.AddWithValue("@uuid", Guid.NewGuid().ToString());
            command.Parameters.AddWithValue("@form2", form.FormB);
            command.Parameters.AddWithValue("@ttnN", form.TTNNumber);
            command.Parameters.AddWithValue("@TTNdate", form.TTNDate);
            command.Parameters.AddWithValue("@Shipping", form.ShippingDate);
            command.Parameters.AddWithValue("@shipper", form.Shipper.ClientRegid);
            command.Parameters.AddWithValue("@consignee", form.Consignee.ClientRegid);
            command.Parameters.AddWithValue("@product", form.Product.AlcCode);
            command.Parameters.AddWithValue("@quantity", form.Quantity);
            SqlNotQuery(command);
            Close();
        }
        public String GEtProudceruuid(String ClientRegid)
        {
            Open();

            var uuid = "";
            var command = new SQLiteCommand
            {
                CommandText = "Select uuid from Producer where ClientRegID=@client"
            };
            command.Parameters.AddWithValue("@client", ClientRegid);
            using(var reader = DataReader(command))
            {
                if (!reader.HasRows)
                {
                    Close();
                    return uuid;
                }
                while (reader.Read())
                {
                    uuid = reader["uuid"].ToString();
                }


            }
            Close();
            return uuid;
        }


        public void SetFormAB(FormAB formAB)
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "INSERT INTO FormAB(AlcCode,uuid,FormA,FormB) VALUES(@AlcCode,@uuid,@FormA,@FormB)"
            };
            command.Parameters.AddWithValue("@AlcCode", formAB.AlkCode);
            command.Parameters.AddWithValue("@uuid", formAB.UUID);
            command.Parameters.AddWithValue("@FormA", formAB.FormA);
            command.Parameters.AddWithValue("@FormB", formAB.FormB);
            SqlNotQuery(command);
            Close();
        }
        public void InsertRefid(String query, String refid)
        {
            Open();
            var command = new SQLiteCommand { CommandText = "INSERT INTO refidTable(TypeQuerty,refid) VALUES(@Param,@refid)" };
            command.Parameters.AddWithValue("@Param", query);
            command.Parameters.AddWithValue("@refid", refid);
            SqlNotQuery(command);
            Close();
        }

        public int ReportsBigLengCode()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' from Goods where length(code)>13"
            };
           
            using(var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }
        public int CountIsnumerik()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' from IsNumerik where isInt = 0"
            };

            using (var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }
        public List<int> GetIdIsNumerik()
        {
            Open();
            var list = new List<int>();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select id from IsNumerik where isInt = 0"
            };

            using (var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    count = int.Parse(reader["id"].ToString());
                    list.Add(count);
                }
            }
            Close();
            return list;
        }
        public void DeleteweightBarcode()
        {
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Delete From Barcodes where barcode like '%ww.wwwc%'"
            };
            SqlNotQuery(command);
            Close();
        }
        public List<String> GetRefid(String parametr)
        {
            var list = new List<String>();
            Open();
            var readrer = DataReader(new SQLiteCommand { CommandText = "Select refid from refidTable where TypeQuerty='" + parametr + "'" });
            while (readrer.Read())
            {
                if (readrer["refid"].ToString() != "")
                {
                    list.Add(readrer["refid"].ToString());
                }
            }
            Close();
            return list;
        }

        public int CountDoubleCode()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' from IsDoubleCode"
            };

            using (var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }

        public int CounProblemBarkode()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' from barcodes3"
            };

            using (var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }
        public void DeleteRefid(String refid)
        {
            Open();
            var commend = new SQLiteCommand { CommandText = "Delete from refidTable where refid=@ref" };
            commend.Parameters.AddWithValue("@ref", refid);
            SqlNotQuery(commend);
            Close();
        }
        public void InsertExcise(String formB, String formA, String excise, int objid)
        {
            Open();
            var command = new SQLiteCommand { CommandText = "INSERT into EgaisExcise(FormB,FormA,exicise,Objectid,uuid) VALUES(@formB,@formA,@exicise,@Objectid,@uuid)" };
            command.Parameters.AddWithValue("@formB", formB);
            command.Parameters.AddWithValue("@formA", formA);
            command.Parameters.AddWithValue("@exicise", excise);
            command.Parameters.AddWithValue("@Objectid", objid);
            command.Parameters.AddWithValue("@uuid", Guid.NewGuid().ToString());
            SqlNotQuery(command);
            Close();
        }
        public List<String> GetFormB()
        {
            Open();
            var list = new List<String>();
            var command = new SQLiteCommand { CommandText = "Select DISTINCT  FormB from EgaisExcise" };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var formB = reader["FormB"].ToString();
                    list.Add(formB);
                }
            }
            Close();
            return list;
        }

        public void DeleteRefid()
        {
            Open();
            var commend = new SQLiteCommand { CommandText = "Delete from refidTable" };
            SqlNotQuery(commend);
            Close();
        }
        public int isSettingsUTM()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand { CommandText = "select count(*) as'countt' from Settings" };
            using (var reader = DataReader(command))
            {

                reader.Read();
                count = int.Parse(reader["countt"].ToString());
            
            }
            
             Close();
            return count;
        }

        public int CountWeightBarocde()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' From Barcodes where barcode like '%ww.wwwc%'"
            };

            using (var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }

        public List<String> GetMeasure()
        {
            var list = new List<String>();
            Open();
            var command = new SQLiteCommand
            {
                CommandText = "Select DISTINCT Measure from Goods"
            };
            using(var reader = DataReader(command))
            {
                while (reader.Read())
                {
                    var measure = reader["Measure"].ToString();
                    list.Add(measure);
                }
            }
            Close();
            return list;
        }

        public int GetCountGoodsNoGroups()
        {
            Open();
            var count = 0;
            var command = new SQLiteCommand
            {
                CommandText = "Select count(*) as 'count' from Goods where Groupid=-1"
            };
            using(var reader = DataReader(command))
            {
                reader.Read();
                count = int.Parse(reader["count"].ToString());
            }
            Close();
            return count;
        }

        private void SqlNotQuery(SQLiteCommand command)
        {
            command.Connection = sqliteConnection;
            command.ExecuteNonQuery();
        }
        private SQLiteDataReader DataReader(SQLiteCommand command)
        {
            command.Connection = sqliteConnection;
            return command.ExecuteReader();
        }

        private void CreateTable()
        {
            Open();
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "CREATE  TABLE  IF NOT EXISTS 'Goods' ('id'	INTEGER,'mid'	INTEGER,'uuid'	TEXT,'Code'	TEXT,'Name'	TEXT,'Name2' TEXT, 'Catalog' TEXT," +
                "'Groupid'	INTEGER,'type'	INTEGER,'mark'	INTEGER,'Measure' TEXT,'Catalog2' TEXT, PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "CREATE TABLE IF NOT EXISTS 'Partnerts' ('id'	INTEGER,'uuid'	TEXT,'mid'	INTEGER,'Company'	TEXT,'inn'	TEXT,'Kpp'	" +
                "TEXT,'type'	INTEGER,'CardNuber'	TEXT,'Groupid' INTEGER ,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "CREATE TABLE IF NOT EXISTS 'Objects' ('id'	INTEGER,'mid'	INTEGER,'Name'	TEXT,'uuid'	TEXT,'TypePrice'	INTEGER,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS  'Barcodes3' ('id'	INTEGER,'mid'	INTEGER,'Barcode'	TEXT,'Measure'	INTEGER,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS 'GoodsGroups' ('id'	INTEGER,'mid'	INTEGER,'name'	TEXT,'code' TEXT,'uuid'	TEXT,'ruuid'	TEXT,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS  'Barcodes' ('id'	INTEGER,'mid'	INTEGER,'Barcode'	TEXT,'Measure'	INTEGER,'uuid' TEXT,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS 'Prices' ('id'	INTEGER,'type'	INTEGER,'mId'	INTEGER,'Price'	REAL,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS 'Store' ('id'	INTEGER,'mId'	INTEGER,'objid'	INTEGER,'qtty'	REAL,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "CREATE VIEW IF NOT EXISTS ExelNSI as Select g.code,g.name,g.Name2,g.Measure,(SELECT gg.name from GoodsGroups gg where gg.mid=g.Groupid) as 'Groups'," +
                "(Select b.Barcode from Barcodes b where b.mid=g.mid limit 1) as 'Barcode' from Goods g"
            });

            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE VIEW  IF NOT EXISTS IsNumerik as Select code,ID,(cast(cast(code AS INTEGER) AS TEXT) = code)as isInt from Goods "
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "Create view IF NOT EXISTS IsDoubleCode as SELECT * From Goods where code in (Select code From Goods where code<>'' GROUP by code HAVING count(code)>1)"
            });
           
            SqlNotQuery(new SQLiteCommand { CommandText = "CREATE TABLE  IF NOT EXISTS 'Product' ('id'	INTEGER,'uuid' TEXT,'Name'	TEXT,'Capacity'	REAL,'UntiType'	" +
                "TEXT,'AlcoCode'	TEXT,'AlcVolume'	REAL,'ProductVCode'	INTEGER,'ClientRegIdP'	TEXT,PRIMARY KEY('id' AUTOINCREMENT));" });
            SqlNotQuery(new SQLiteCommand {
                CommandText = "CREATE TABLE IF NOT EXISTS 'FormAB' ('id'INTEGER,'AlcCode' TEXT,'uuid' TEXT,'FormA' TEXT,'FormB' TEXT, PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText = "CREATE TABLE  IF NOT EXISTS 'Producer' ('id'INTEGER,'FullName'	TEXT,'uuid' TEXT,'ShortName'	TEXT," +
                "'INN' TEXT,'KPP'	TEXT,'ClientRegID'	TEXT,'Address'	TEXT,'Coutry'	INTEGER,PRIMARY KEY('id' AUTOINCREMENT))"
            });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE  IF NOT EXISTS 'LinkGoodsProduct' ('puuid' TEXT, 'guuid' TEXT)"
            });
            SqlNotQuery(new SQLiteCommand { CommandText = "CREATE TABLE IF NOT EXISTS 'refidTable' ('id'	INTEGER,'TypeQuerty'	TEXT,'refid'	TEXT,PRIMARY KEY('id' AUTOINCREMENT))" });
            SqlNotQuery(new SQLiteCommand { CommandText = "CREATE TABLE IF NOT EXISTS 'Settings' ('id'	INTEGER,'URL'	TEXT DEFAULT 'localhost'," +
                "'Port'	TEXT(4) DEFAULT 8080,'FSRAR'	TEXT DEFAULT 000000000000,PRIMARY KEY('id' AUTOINCREMENT))" });
            SqlNotQuery(new SQLiteCommand { CommandText = "CREATE TABLE IF NOT EXISTS 'ReplyForm2Data' ('id'	INTEGER,'uuid'	TEXT,'Form2'	TEXT,'TTNNumber'	" +
                "TEXT,'TTNDate'	INTEGER,'ShippingDate'	INTEGER,'Shipper'	TEXT,'Consignee'	TEXT,'Product'	TEXT,'Quantity'	REAL,PRIMARY KEY('id' AUTOINCREMENT));" });
            SqlNotQuery(new SQLiteCommand { CommandText = "CREATE TABLE IF NOT EXISTS 'EgaisExcise' ('id'	INTEGER,'uuid'	TEXT,'FormB'	TEXT,'FormA'	" +
                "TEXT,'exicise'	TEXT,'Objectid'	INTEGER,PRIMARY KEY('id' AUTOINCREMENT));" });
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE TABLE IF NOT EXISTS 'ReplyForm1Data' ('id'	INTEGER,'uuid'	TEXT,'FormA'	TEXT,'OriginalDocNumber'	TEXT,'OriginalDocDate'	INTEGER,'Product'	TEXT," +
                "'BottlingDate'	INTEGER,'Quantity'	REAL,'EGAISNumber'	TEXT,'EGAISDate'	INTEGER,PRIMARY KEY('id' AUTOINCREMENT))"
            }
            );
            SqlNotQuery(new SQLiteCommand
            {
                CommandText= "CREATE VIEW IF NOT EXISTS barcodeAlk as Select * from LinkGoodsProduct where puuid in (Select puuid From LinkGoodsProduct where puuid<>'' group by puuid HAVING count(puuid)>1)"
            });
            Close();
        }
        public void UpdateBase()
        {
            Close();
            File.Delete(@"microinvest.db");
            CreateBase();

        }

    }
}
