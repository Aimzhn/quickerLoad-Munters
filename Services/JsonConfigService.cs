using QuickerLoad.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace QuickerLoad.Services
{
    public class JsonConfigService
    {
        public List<DataMapping> LoadMappings(string path)
        {
            var json = File.ReadAllText(path);
            var root = JObject.Parse(json);
            if (root["DataMappings"] == null)
            {
                // 如果 "DataMappings" 不存在或为 null，返回一个空列表
                return new List<DataMapping>();
            }
            else
            {
                return root["DataMappings"].ToObject<List<DataMapping>>();
            }
        }
    }
}