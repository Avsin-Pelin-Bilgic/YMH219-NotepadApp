using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public class NoteStorageService
    {
        private readonly string _jsonFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public string StoragePath => _jsonFilePath;

        public NoteStorageService(string fileName = "notlar_veritabani.json")
        {
            _jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        public List<Not> LoadNotes(out string statusMessage)
        {
            try
            {
                if (!File.Exists(_jsonFilePath))
                {
                    statusMessage = "Yeni JSON veritabani olusturuldu.";
                    var emptyList = new List<Not>();
                    SaveNotes(emptyList);
                    return emptyList;
                }

                string jsonContent;
                using (StreamReader reader = new StreamReader(_jsonFilePath, Encoding.UTF8))
                {
                    jsonContent = reader.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(jsonContent))
                {
                    statusMessage = "Bos veritabani dosyasi sifirlandi.";
                    return new List<Not>();
                }

                var notes = JsonSerializer.Deserialize<List<Not>>(jsonContent, _jsonOptions);
                statusMessage = $"{notes?.Count ?? 0} adet not JSON dosyasindan yuklendi.";
                return notes ?? new List<Not>();
            }
            catch (JsonException)
            {
                string backupPath = _jsonFilePath + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                if (File.Exists(_jsonFilePath))
                {
                    File.Copy(_jsonFilePath, backupPath, true);
                }

                statusMessage = "Bozuk JSON dosyasi tespit edildi, yedeklenip yeni liste acildi!";
                var freshList = new List<Not>();
                SaveNotes(freshList);
                return freshList;
            }
            catch (Exception ex)
            {
                statusMessage = $"Dosya okuma hatasi: {ex.Message}";
                return new List<Not>();
            }
        }

        public void SaveNotes(List<Not> notes)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(notes, _jsonOptions);
                using (StreamWriter writer = new StreamWriter(_jsonFilePath, false, Encoding.UTF8))
                {
                    writer.Write(jsonString);
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"Notlar JSON dosyasina kaydedilemedi: {ex.Message}", ex);
            }
        }

        public void ExportNoteAsTxt(Not note, string targetFilePath)
        {
            if (note == null) throw new ArgumentNullException(nameof(note));

            using (StreamWriter writer = new StreamWriter(targetFilePath, false, Encoding.UTF8))
            {
                writer.WriteLine($"BASLIK    : {note.Baslik}");
                writer.WriteLine($"KATEGORI  : {note.Kategori}");
                writer.WriteLine($"OLUSTURMA : {note.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine($"GUNCELLEME: {note.GuncellemeTarihi:dd.MM.yyyy HH:mm:ss}");
                writer.WriteLine(new string('-', 50));
                writer.WriteLine();
                writer.WriteLine(note.Icerik);
            }
        }
    }
}
