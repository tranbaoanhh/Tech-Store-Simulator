using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;
namespace TechStoreSimulator
{
    [Serializable] public class StoreSave
    {
        public int version = 1;
        public int money, purchases, revenue, sales;
        public List<Product> products;
        public bool hasPosition;
        public Vector3 position;
        public BusinessState campaign;
    }
    public class SaveGameService
    {
        readonly string customPath;
        public SaveGameService(string path = null) { customPath = path; }
        public string PathName => customPath ?? Path.Combine(Application.persistentDataPath, "tech-store.json");
        public bool Exists => File.Exists(PathName);
        public bool Save(StoreSave data, out string error)
        {
            try {
                Validate(data);
                Directory.CreateDirectory(Path.GetDirectoryName(PathName));
                string temp = PathName + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                if (Exists) File.Replace(temp, PathName, PathName + ".bak");
                else File.Move(temp, PathName);
                error = "Game saved."; return true;
            } catch (Exception e) { error = "Save failed: " + e.Message; return false; }
        }
        public bool Load(out StoreSave data, out string error)
        {
            data = null;
            try {
                string json = File.ReadAllText(PathName);
                // Parse structure before JsonUtility can silently substitute missing fields or coerce numbers.
                var root = JObject.Parse(json, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                foreach (string field in new [] { "version", "money", "purchases", "revenue", "sales" }) RequireInteger(root, field);
                if (root["hasPosition"]?.Type != JTokenType.Boolean || !(root["products"] is JArray catalog) || !(root["position"] is JObject position))
                    throw new InvalidDataException("Missing or invalid data type.");
                foreach (string axis in new [] { "x", "y", "z" })
                    if (position[axis] == null || (position[axis].Type != JTokenType.Float && position[axis].Type != JTokenType.Integer))
                        throw new InvalidDataException("Invalid position.");
                foreach (var token in catalog) {
                    if (!(token is JObject product) || product["id"]?.Type != JTokenType.String || product["displayName"]?.Type != JTokenType.String)
                        throw new InvalidDataException("Invalid catalog.");
                    RequireInteger(product, "price"); RequireInteger(product, "stock");
                }
                var candidate = JsonUtility.FromJson<StoreSave>(json);
                if(candidate.version>=2 && !(root["campaign"] is JObject))throw new InvalidDataException("Missing campaign progress.");
                if(candidate.version>=2)
                {
                    var campaign=(JObject)root["campaign"];
                    if(campaign["shelves"]!=null)
                    {
                        if(!(campaign["shelves"] is JArray shelves))throw new InvalidDataException("Invalid shelf allocation data.");
                        foreach(var token in shelves){if(!(token is JObject section)||section["id"]?.Type!=JTokenType.String||section["productId"]?.Type!=JTokenType.String)throw new InvalidDataException("Invalid shelf section.");RequireInteger(section,"quantity");RequireInteger(section,"capacity");}
                    }
                    foreach(string key in new[]{"level","debt","day","tutorial","orders","served","scans","dayRevenue"})RequireInteger(campaign,key);
                    foreach(string key in new[]{"costOfGoods","expenses","dayCost"})if(campaign[key]?.Type!=JTokenType.Integer || campaign[key].Value<decimal>()<0 || campaign[key].Value<decimal>()>long.MaxValue)throw new InvalidDataException("Invalid business figures.");
                    foreach(string key in new[]{"dayCostOfGoods","dayRentCost","dayElectricityCost","dayWagesCost"})if(campaign[key]!=null&&(campaign[key].Type!=JTokenType.Integer||campaign[key].Value<decimal>()<0||campaign[key].Value<decimal>()>long.MaxValue))throw new InvalidDataException("Invalid daily expense breakdown.");
                    if(campaign["rentDaysRemaining"]!=null&&(campaign["rentDaysRemaining"].Type!=JTokenType.Integer||campaign["rentDaysRemaining"].Value<int>()<0||campaign["rentDaysRemaining"].Value<int>()>30))throw new InvalidDataException("Invalid rent schedule.");
                    if(campaign["rentScheduleInitialized"]!=null&&campaign["rentScheduleInitialized"].Type!=JTokenType.Boolean)throw new InvalidDataException("Invalid rent schedule state.");
                    if(campaign["started"]?.Type!=JTokenType.Boolean || campaign["open"]?.Type!=JTokenType.Boolean || !(campaign["shipments"] is JArray) || !(campaign["achievements"] is JArray) || campaign["clock"]==null || (campaign["clock"].Type!=JTokenType.Float && campaign["clock"].Type!=JTokenType.Integer))throw new InvalidDataException("Missing campaign data.");
                    if(campaign["nextCustomerUsesCard"]!=null&&campaign["nextCustomerUsesCard"].Type!=JTokenType.Boolean)throw new InvalidDataException("Invalid checkout payment sequence.");
                    if(campaign["licenseSchemaVersion"]!=null&&(campaign["licenseSchemaVersion"].Type!=JTokenType.Integer||campaign["licenseSchemaVersion"].Value<int>()<0||campaign["licenseSchemaVersion"].Value<int>()>1))throw new InvalidDataException("Invalid license progress.");
                    if(campaign["licenses"]!=null&&!(campaign["licenses"] is JArray))throw new InvalidDataException("Invalid license progress.");
                    if(campaign["licenseSchemaVersion"]!=null&&campaign["licenseSchemaVersion"].Value<int>()==1&&!(campaign["licenses"] is JArray))throw new InvalidDataException("Missing license progress.");
                    if(campaign["licenses"] is JArray licenseIds)
                    {
                        var uniqueLicenses=new HashSet<string>();
                        foreach(var token in licenseIds)if(token.Type!=JTokenType.String||string.IsNullOrWhiteSpace(token.Value<string>())||!uniqueLicenses.Add(token.Value<string>()))throw new InvalidDataException("Invalid license progress.");
                    }
                    foreach(var item in (JArray)campaign["shipments"])
                    {
                        if(!(item is JObject box) || box["id"]?.Type!=JTokenType.String || box["orderId"]?.Type!=JTokenType.String || box["productId"]?.Type!=JTokenType.String || box["arrived"]?.Type!=JTokenType.Boolean || box["opened"]?.Type!=JTokenType.Boolean || !(box["position"] is JObject location) || box["due"]==null || (box["due"].Type!=JTokenType.Float && box["due"].Type!=JTokenType.Integer))throw new InvalidDataException("Missing delivery box data.");
                        RequireInteger(box,"quantity");foreach(string axis in new[]{"x","y","z"})if(location[axis]==null || (location[axis].Type!=JTokenType.Float && location[axis].Type!=JTokenType.Integer))throw new InvalidDataException("Invalid box position.");
                    }
                }
                if(candidate.version>=3){var c=(JObject)root["campaign"];if(!(c["furniture"] is JArray items)||c["activeCheckout"]?.Type!=JTokenType.String)throw new InvalidDataException("Missing furniture ownership.");foreach(string key in new[]{"furnitureSpent","furnitureResale"})if(c[key]?.Type!=JTokenType.Integer||c[key].Value<decimal>()<0||c[key].Value<decimal>()>long.MaxValue)throw new InvalidDataException("Invalid furniture ledger.");foreach(var token in items){if(!(token is JObject item)||item["id"]?.Type!=JTokenType.String||item["definitionId"]?.Type!=JTokenType.String||!(item["position"] is JObject p))throw new InvalidDataException("Missing furniture data.");foreach(string key in new[]{"paid","resale","condition","status"})RequireInteger(item,key);foreach(string key in new[]{"yaw","due","repairDue"})if(item[key]==null||(item[key].Type!=JTokenType.Float&&item[key].Type!=JTokenType.Integer))throw new InvalidDataException("Invalid furniture state.");foreach(string axis in new[]{"x","y","z"})if(p[axis]==null||(p[axis].Type!=JTokenType.Float&&p[axis].Type!=JTokenType.Integer))throw new InvalidDataException("Invalid furniture position.");}}
                Validate(candidate); data = candidate;
                error = "Game loaded."; return true;
            } catch (Exception e) { error = "Load failed: " + e.Message; return false; }
        }
        static void RequireInteger(JObject obj, string field)
        {
            var token = obj[field];
            if (token == null || token.Type != JTokenType.Integer || token.Value<decimal>() < 0 || token.Value<decimal>() > int.MaxValue)
                throw new InvalidDataException("Missing or invalid value: " + field);
        }
        public static void Validate(StoreSave data)
        {
            if (data == null || (data.version != 1 && data.version != 2 && data.version != 3) || (data.version>=2 && data.campaign==null) || data.money < 0 || data.purchases < 0 || data.revenue < 0 || data.sales < 0 || data.products == null)
                throw new InvalidDataException("Invalid game data.");
            var ids = new HashSet<string>();
            foreach (var p in data.products)
                if (p == null || string.IsNullOrWhiteSpace(p.id) || p.id != p.id.Trim() || !ids.Add(p.id) || string.IsNullOrWhiteSpace(p.displayName) || p.price < 0 || p.stock < 0)
                    throw new InvalidDataException("Invalid catalog.");
            if (data.hasPosition && (float.IsNaN(data.position.sqrMagnitude) || float.IsInfinity(data.position.sqrMagnitude)))
                throw new InvalidDataException("Invalid position.");
            BusinessCampaign.Validate(data.campaign,data.products);
        }
    }
}
