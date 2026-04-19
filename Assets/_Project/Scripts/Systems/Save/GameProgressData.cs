[System.Serializable]
public class GameProgressData
{
    public string savedSceneName = ""; // Добавляем
    public string currentLocationId = "";
    public PlayerGender playerGender = PlayerGender.Unspecified;
    
    // По мере роста игры ты просто будешь добавлять сюда новые поля:
    // public int playerLevel = 1;
    // public float playerHealth = 100f;
    // public List<string> inventoryItems = new List<string>();
}