using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CVSection
{
    public string buttonTitle = "Yeni Bölüm";
    [TextArea(4, 10)]
    public string description = "Bu bölümle ilgili detaylar...";
    public Sprite photo; // UI'da gösterilecek fotoğraf
    public GameObject custom3DModel; // Quaternius'tan seçtiğin uzay objesi (Uydu, Kapsül, Roket vb.)
    public Color fallbackColor = new Color(0.2f, 0.7f, 1f); // Model sürüklenmezse kullanılacak renk
}

[CreateAssetMenu(fileName = "YeniCVData", menuName = "CV/CV Data", order = 1)]
public class CVData : ScriptableObject
{
    public string fullName = "Ad Soyad";
    public string jobTitle = "Unity / WebGL Geliştirici";
    public List<CVSection> sections = new List<CVSection>();
}