using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace LTHDT.Modal
{
    public class FileStorage : Singleton<FileStorage>
    {
        private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            PreserveReferencesHandling = PreserveReferencesHandling.None, // ❗ Không cần tracking reference
            ObjectCreationHandling = ObjectCreationHandling.Replace,       // ❗ Tạo object mới hoàn toàn khi Load
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,          // ❗ Bỏ qua vòng tham chiếu nếu có
            Formatting = Formatting.Indented
        };

        /// <summary>
        /// Lưu dữ liệu ra file JSON.
        /// </summary>
        public bool SaveToFile<T>(string path, T obj)
        {
            try
            {
                string json = JsonConvert.SerializeObject(obj, jsonSettings);
                File.WriteAllText(path, json, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message, "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Đọc dữ liệu từ file JSON. 
        /// Nếu lỗi hoặc file trống => trả về default(T).
        /// </summary>
        public T LoadFromFile<T>(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("File not found: " + path, "Load Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return default(T);
                }

                string json = File.ReadAllText(path, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(json))
                {
                    MessageBox.Show("File is empty: " + path, "Load Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return default(T);
                }

                T obj = JsonConvert.DeserializeObject<T>(json, jsonSettings);
                return obj;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message, "LoadFromFile Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return default(T);
            }
        }
    }
}