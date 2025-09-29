public class WeaponIconManager
{
    private Dictionary<string, int> weaponIcons = new Dictionary<string, int>();

    public void LoadWeaponIcons(string folderPath)
    {
        string[] files = Directory.GetFiles(folderPath, "*.png");
        foreach (var file in files)
        {
            string weaponName = Path.GetFileNameWithoutExtension(file).ToLower();
            int textureId = 0;
            weaponIcons[weaponName] = textureId;
        }
    }

    public int GetWeaponIcon(string weaponName)
    {
        weaponName = weaponName.ToLower();
        return weaponIcons.ContainsKey(weaponName) ? weaponIcons[weaponName] : 0;
    }
}