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
                error = "Đã lưu trò chơi."; return true;
            } catch (Exception e) { error = "Lưu thất bại: " + e.Message; return false; }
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
                    throw new InvalidDataException("Thieu hoac sai kieu du lieu.");
                foreach (string axis in new [] { "x", "y", "z" })
                    if (position[axis] == null || (position[axis].Type != JTokenType.Float && position[axis].Type != JTokenType.Integer))
                        throw new InvalidDataException("Vi tri khong hop le.");
                foreach (var token in catalog) {
                    if (!(token is JObject product) || product["id"]?.Type != JTokenType.String || product["displayName"]?.Type != JTokenType.String)
                        throw new InvalidDataException("Danh muc khong hop le.");
                    RequireInteger(product, "price"); RequireInteger(product, "stock");
                }
                var candidate = JsonUtility.FromJson<StoreSave>(json);
                if(candidate.version==2 && !(root["campaign"] is JObject))throw new InvalidDataException("Thiếu tiến trình chiến dịch.");
                if(candidate.version==2)
                {
                    var campaign=(JObject)root["campaign"];
                    foreach(string key in new[]{"level","debt","day","tutorial","orders","served","scans","dayRevenue"})RequireInteger(campaign,key);
                    foreach(string key in new[]{"costOfGoods","expenses","dayCost"})if(campaign[key]?.Type!=JTokenType.Integer || campaign[key].Value<decimal>()<0 || campaign[key].Value<decimal>()>long.MaxValue)throw new InvalidDataException("Số liệu kinh doanh không hợp lệ.");
                    if(campaign["started"]?.Type!=JTokenType.Boolean || campaign["open"]?.Type!=JTokenType.Boolean || !(campaign["shipments"] is JArray) || !(campaign["achievements"] is JArray) || campaign["clock"]==null || (campaign["clock"].Type!=JTokenType.Float && campaign["clock"].Type!=JTokenType.Integer))throw new InvalidDataException("Thiếu dữ liệu chiến dịch.");
                    foreach(var item in (JArray)campaign["shipments"])
                    {
                        if(!(item is JObject box) || box["id"]?.Type!=JTokenType.String || box["orderId"]?.Type!=JTokenType.String || box["productId"]?.Type!=JTokenType.String || box["arrived"]?.Type!=JTokenType.Boolean || box["opened"]?.Type!=JTokenType.Boolean || !(box["position"] is JObject location) || box["due"]==null || (box["due"].Type!=JTokenType.Float && box["due"].Type!=JTokenType.Integer))throw new InvalidDataException("Thùng hàng thiếu dữ liệu.");
                        RequireInteger(box,"quantity");foreach(string axis in new[]{"x","y","z"})if(location[axis]==null || (location[axis].Type!=JTokenType.Float && location[axis].Type!=JTokenType.Integer))throw new InvalidDataException("Vị trí thùng không hợp lệ.");
                    }
                }
                Validate(candidate); data = candidate;
                error = "Đã tải trò chơi."; return true;
            } catch (Exception e) { error = "Tải thất bại: " + e.Message; return false; }
        }
        static void RequireInteger(JObject obj, string field)
        {
            var token = obj[field];
            if (token == null || token.Type != JTokenType.Integer || token.Value<decimal>() < 0 || token.Value<decimal>() > int.MaxValue)
                throw new InvalidDataException("Thieu hoac sai gia tri " + field);
        }
        public static void Validate(StoreSave data)
        {
            if (data == null || (data.version != 1 && data.version != 2) || (data.version==2 && data.campaign==null) || data.money < 0 || data.purchases < 0 || data.revenue < 0 || data.sales < 0 || data.products == null)
                throw new InvalidDataException("Du lieu game khong hop le.");
            var ids = new HashSet<string>();
            foreach (var p in data.products)
                if (p == null || string.IsNullOrWhiteSpace(p.id) || p.id != p.id.Trim() || !ids.Add(p.id) || string.IsNullOrWhiteSpace(p.displayName) || p.price < 0 || p.stock < 0)
                    throw new InvalidDataException("Danh muc khong hop le.");
            if (data.hasPosition && (float.IsNaN(data.position.sqrMagnitude) || float.IsInfinity(data.position.sqrMagnitude)))
                throw new InvalidDataException("Vi tri khong hop le.");
            BusinessCampaign.Validate(data.campaign,data.products);
        }
    }
}
