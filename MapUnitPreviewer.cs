
using UnityEngine;

public class MapUnitPreviewer : MonoBehaviour
{
    public static MapUnitPreviewer manager;

    [SerializeField] private Selectable current;
    [SerializeField] private UI_UnitPreviewLoader loader;

    private Unit loadedUnit;

    private void Awake()
    {
        manager = this;
        PlayerSelection.OnNewHighlight += LoadPreview;
    }

    private void Start()
    {
        Close();
    }

    private void Update()
    {
        if (!current || !loader) return;

        if (current is HexWalker walker && walker.PlayerVisible())
        {
            if (walker.Parent != loadedUnit)
                Load(walker.Parent);
        }
        else if (loadedUnit != null)
        {
            loader.SetActive(false);
            loadedUnit = null;
        }
    }

    private void OnDestroy()
    {
        if (manager == this)
            manager = null;

        PlayerSelection.OnNewHighlight -= LoadPreview;
    }

    private void Load(Unit unit)
    {
        if (!loader) return;

        loadedUnit = unit;

        if (unit != null)
        {
            loader.SetActive(true);
            loader.LoadUnit(unit);
        }
        else
        {
            loader.SetActive(false);
        }
    }

    private void Load(Selectable obj)
    {
        if (!loader) return;

        current = obj;

        if (current is HexWalker walker && walker.PlayerVisible())
            Load(walker.Parent);
        else
            Load((Unit)null);
    }

    private void Close()
    {
        current = null;
        loadedUnit = null;

        if (loader)
            loader.SetActive(false);
    }

    public static void LoadPreview(Unit u)
    {
        if (!manager) return;

        manager.Load(u);
    }

    public static void LoadPreview(Selectable obj)
    {
        if (!manager) return;

        manager.Load(obj);
    }

    public static void ClosePreview()
    {
        if (!manager) return;

        manager.Close();
    }
}
