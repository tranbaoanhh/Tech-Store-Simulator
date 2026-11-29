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
                error = "Da luu game."; return true;
            } catch (Exception e) { error = "Luu that bai: " + e.Message; return false; }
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
                Validate(candidate); data = candidate;
                error = "Da tai game."; return true;
            } catch (Exception e) { error = "Tai that bai: " + e.Message; return false; }
        }
        static void RequireInteger(JObject obj, string field)
        {
            var token = obj[field];
            if (token == null || token.Type != JTokenType.Integer || token.Value<decimal>() < 0 || token.Value<decimal>() > int.MaxValue)
                throw new InvalidDataException("Thieu hoac sai gia tri " + field);
        }
        public static void Validate(StoreSave data)
        {
            if (data == null || data.version != 1 || data.money < 0 || data.purchases < 0 || data.revenue < 0 || data.sales < 0 || data.products == null)
                throw new InvalidDataException("Du lieu game khong hop le.");
            var ids = new HashSet<string>();
            foreach (var p in data.products)
                if (p == null || string.IsNullOrWhiteSpace(p.id) || p.id != p.id.Trim() || !ids.Add(p.id) || string.IsNullOrWhiteSpace(p.displayName) || p.price < 0 || p.stock < 0)
                    throw new InvalidDataException("Danh muc khong hop le.");
            if (data.hasPosition && (float.IsNaN(data.position.sqrMagnitude) || float.IsInfinity(data.position.sqrMagnitude)))
                throw new InvalidDataException("Vi tri khong hop le.");
        }
    }
}
