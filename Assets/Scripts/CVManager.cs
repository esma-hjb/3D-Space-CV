using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CVManager : MonoBehaviour
{
    [Header("Veri Kaynağı")]
    public CVData cvData;

    [Header("UI Referansları")]
    public GameObject infoPanel;
    public Text titleText;
    public Text descriptionText;
    public Image photoImage;

    private int currentSectionIndex = -1;

    private void Start()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        BuildSideMenu();
    }

    private void Update()
    {
        // Sol tık yapıldığında 3D istasyonu Raycast ile doğrudan bul
        if (Input.GetMouseButtonDown(0))
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning("[HATA] Sahnede 'MainCamera' etiketli (Tag) bir kamera bulunamadı!");
                return;
            }

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 2000f))
            {
                Debug.Log($"[RAYCAST ÇARPTI] Çarpan Obje: {hit.collider.gameObject.name}");

                SpaceCVPoint point = hit.collider.GetComponentInParent<SpaceCVPoint>();
                if (point != null)
                {
                    string title = (cvData != null && point.sectionIndex >= 0 && point.sectionIndex < cvData.sections.Count)
                        ? cvData.sections[point.sectionIndex].buttonTitle
                        : "Tanımsız";

                    Debug.Log($"[AÇILIYOR] Obje: {point.gameObject.name} | Bölüm: {title} | Index: {point.sectionIndex}");
                    ShowSection(point.sectionIndex);
                }
            }
            else
            {
                Debug.Log("[RAYCAST] Hiçbir 3D objeye çarpmadı (Boşluğa tıklandı).");
            }
        }
    }

    private void BuildSideMenu()
    {
        if (cvData == null || cvData.sections == null || cvData.sections.Count == 0)
            return;

        if (transform.Find("Side_Menu_Panel") != null)
            return;

        GameObject menuObj = new GameObject("Side_Menu_Panel");
        menuObj.transform.SetParent(transform, false);

        RectTransform menuRect = menuObj.AddComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0f, 0.5f);
        menuRect.anchorMax = new Vector2(0f, 0.5f);
        menuRect.pivot = new Vector2(0f, 0.5f);
        menuRect.anchoredPosition = new Vector2(30f, 0f);
        menuRect.sizeDelta = new Vector2(240f, 75f * cvData.sections.Count);

        VerticalLayoutGroup layout = menuObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 12f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        for (int i = 0; i < cvData.sections.Count; i++)
        {
            int index = i;
            GameObject btnObj = new GameObject($"MenuBtn_{cvData.sections[i].buttonTitle}");
            btnObj.transform.SetParent(menuObj.transform, false);

            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.1f, 0.16f, 0.3f, 0.92f);

            Button btn = btnObj.AddComponent<Button>();
            btn.onClick.AddListener(() => ShowSection(index));

            GameObject txtObj = new GameObject("Text");
            txtObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRect = txtObj.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(12f, 4f);
            txtRect.offsetMax = new Vector2(-12f, -4f);

            Text txt = txtObj.AddComponent<Text>();
            txt.font = defaultFont;
            txt.text = cvData.sections[i].buttonTitle;
            txt.fontSize = 22;
            txt.color = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
        }
    }

    public void ShowSection(int index)
    {
        if (cvData == null || index < 0 || index >= cvData.sections.Count)
            return;

        // Aynı bölüme tekrar tıklandıysa paneli kapat
        if (infoPanel != null && infoPanel.activeSelf && currentSectionIndex == index)
        {
            ClosePanel();
            return;
        }

        currentSectionIndex = index;
        CVSection section = cvData.sections[index];

        if (infoPanel != null) infoPanel.SetActive(true);
        if (titleText != null) titleText.text = section.buttonTitle;
        if (descriptionText != null) descriptionText.text = section.description;

        if (photoImage != null)
        {
            if (section.photo != null)
            {
                photoImage.gameObject.SetActive(true);
                photoImage.sprite = section.photo;
                photoImage.preserveAspect = true;
            }
            else
            {
                photoImage.gameObject.SetActive(false);
            }
        }
    }

    public void ClosePanel()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        currentSectionIndex = -1;
    }
}