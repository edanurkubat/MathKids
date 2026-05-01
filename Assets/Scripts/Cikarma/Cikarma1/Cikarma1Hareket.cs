using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Cikarma1Hareket : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Canvas canvas;
    RectTransform rectTransform;
    CanvasGroup canvasGroup;
    Image[] golgeler;
    Vector2 baslangicPozisyon;
    Transform golgeParent;
    public GameObject TebriklerPanel;

    // Static deðiþkenler - tüm objeler arasýnda paylaþýlýr
    static int toplamObje = 5; // 5 resim olduðu için
    static int yerlestirilenObje = 0;

    void Start()
    {
        // Canvas'ý bul
        canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();

        // CanvasGroup ekle (yoksa)
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Baþlangýç pozisyonunu kaydet
        baslangicPozisyon = rectTransform.anchoredPosition;

        // SAHNE YENÝ YÜKLENDÝÐÝNDE SAYACI SIFIRLA
        // Ýlk obje yüklendiðinde sayacý sýfýrla
        if (yerlestirilenObje >= toplamObje)
        {
            yerlestirilenObje = 0;
            Debug.Log("Sayaç sýfýrlandý!");
        }

        // Gölge parent'ýný bul
        golgeParent = GameObject.Find("gölge")?.transform;
        if (golgeParent != null)
        {
            // Gölge parent'ýnýn altýndaki tüm Image'larý bul
            golgeler = golgeParent.GetComponentsInChildren<Image>();
            Debug.Log("Bulunan gölge sayýsý: " + golgeler.Length);
        }
        else
        {
            Debug.LogError("'gölge' isimli obje bulunamadý!");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Sürükleme baþladýðýnda objeyi yarý saydam yap
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        // Objeyi en öne getir
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Mouse pozisyonunu takip et
        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Sürükleme bittiðinde normal haline getir
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Gölgelerle kontrol et
        bool eslesti = false;

        if (golgeler != null)
        {
            foreach (Image golge in golgeler)
            {
                if (golge != null && gameObject.name == golge.gameObject.name)
                {
                    float mesafe = Vector2.Distance(
                        rectTransform.position,
                        golge.rectTransform.position
                    );

                    if (mesafe <= 100f) // UI için pixel cinsinden mesafe
                    {
                        rectTransform.position = golge.rectTransform.position;
                        eslesti = true;

                        // Scripti devre dýþý býrak (tekrar hareket etmesin)
                        this.enabled = false;

                        // SKOR EKLE - YENÝ EKLENEN (HER EÞLEÞMEDE)
                        if (SkorManager.Instance != null)
                        {
                            SkorManager.Instance.SkorEkle(1);
                        }

                        // Yerleþtirilen obje sayýsýný artýr
                        yerlestirilenObje++;
                        Debug.Log("Yerleþtirilen: " + yerlestirilenObje + "/" + toplamObje);

                        // TÜM objeler yerleþtirildiyse paneli aç
                        if (yerlestirilenObje >= toplamObje)
                        {
                            Debug.Log("Tebrikler paneli açýlýyor!");
                            TebriklerPanel.SetActive(true);
                        }

                        break;
                    }
                }
            }
        }

        // Eþleþme yoksa baþlangýç pozisyonuna dön
        if (!eslesti)
        {
            rectTransform.anchoredPosition = baslangicPozisyon;
        }
    }
}