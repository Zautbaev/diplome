using UnityEngine;
using System.IO;

/// <summary>
/// Отвечает исключительно за сохранение и загрузку игрового прогресса.
/// </summary>
public static class GameProgressManager
{
    private static GameProgressData _data = new GameProgressData();
    
    // Путь к файлу сохранения
    private static string SavePath => Path.Combine(Application.persistentDataPath, "game_progress.json");

    public static GameProgressData Data => _data;
    
    // Теперь проверяем наличие сохранения по имени сцены
    public static bool HasSave => !string.IsNullOrEmpty(_data.savedSceneName);

    public static void Load()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                string json = File.ReadAllText(SavePath);
                _data = JsonUtility.FromJson<GameProgressData>(json) ?? new GameProgressData();
                Debug.Log("[GameProgressManager] Прогресс загружен.");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[GameProgressManager] Ошибка при чтении файла: {e.Message}");
                _data = new GameProgressData();
            }
        }
        else
        {
            _data = new GameProgressData();
            Debug.Log("[GameProgressManager] Сохранений нет. Начат новый прогресс.");
        }
    }

    public static void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(_data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"[GameProgressManager] Прогресс сохранен в: {SavePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[GameProgressManager] Не удалось сохранить файл: {e.Message}");
        }
    }

    public static void Reset()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
        _data = new GameProgressData();
        Debug.Log("[GameProgressManager] Прогресс полностью сброшен.");
    }
}