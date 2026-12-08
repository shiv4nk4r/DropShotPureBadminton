using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace DropShot.Plugin;

/// <summary>
/// Makes CharacterMenuManager.CharactersGrid vertically scrollable when the roster overflows.
/// </summary>
internal static class CharacterGridScroll
{
    private const string ScrollRootName = "DropShotCharacterScroll";
    private const string ViewportName = "DropShotScrollViewport";

    public static void EnsureScrollable(object menuManager)
    {
        var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
        if (gridObj is not Component grid)
            return;

        var gridRt = grid.GetComponent<RectTransform>();
        if (gridRt == null)
            return;

        var doubles = AccessTools.Field(menuManager.GetType(), "qbz")?.GetValue(menuManager) as bool? ?? false;
        var scrollRootRt = EnsureHierarchy(grid, gridRt, doubles, out var viewportRt);

        ConfigureContent(gridRt);
        Canvas.ForceUpdateCanvases();

        if (scrollRootRt.rect.width < 32f)
        {
            // Parent layout not ready yet — keep hierarchy, caller should retry next frame.
            DropShotPlugin.Log.LogWarning(
                $"Character grid scroll waiting for layout (viewport={scrollRootRt.rect.width:0}x{scrollRootRt.rect.height:0}).");
            return;
        }

        ResizeContent(grid, gridRt, scrollRootRt);
        ConfigureScrollRect(scrollRootRt.gameObject, viewportRt, gridRt);

        var scroll = scrollRootRt.GetComponent<ScrollRect>();
        if (scroll != null)
            scroll.verticalNormalizedPosition = 1f;

        DropShotPlugin.Log.LogInfo(
            $"Character grid scroll ready: children={grid.transform.childCount}, " +
            $"viewport={scrollRootRt.rect.width:0}x{scrollRootRt.rect.height:0}, contentH={gridRt.rect.height:0}");
    }

    public static IEnumerator EnsureScrollableWhenReady(object menuManager)
    {
        // Layout often reports width=0 during Initialize; wait until the rect is real.
        for (var i = 0; i < 10; i++)
        {
            yield return null;
            EnsureScrollable(menuManager);

            var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
            if (gridObj is not Component grid)
                yield break;

            var root = grid.GetComponentInParent<ScrollRect>()?.GetComponent<RectTransform>()
                       ?? grid.transform.parent?.parent as RectTransform;
            if (root != null && root.rect.width >= 32f)
            {
                ScrollSelectionIntoView(menuManager);
                yield break;
            }
        }

        DropShotPlugin.Log.LogError("Character grid scroll failed to obtain a non-zero viewport width.");
    }

    public static void ScrollSelectionIntoView(object menuManager)
    {
        try
        {
            var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
            if (gridObj is not Component grid)
                return;

            var roster = FindRoster(menuManager);
            var players = AccessTools.Field(menuManager.GetType(), "Players")?.GetValue(menuManager) as System.Collections.IEnumerable
                          ?? AccessTools.Property(menuManager.GetType(), "Players")?.GetValue(menuManager) as System.Collections.IEnumerable;
            if (roster == null || players == null)
                return;

            string? selectedId = null;
            foreach (var player in players)
            {
                var confirmed = AccessTools.Property(player.GetType(), "okg")?.GetValue(player) as bool?;
                if (confirmed == true)
                    continue;
                selectedId = AccessTools.Property(player.GetType(), "okf")?.GetValue(player) as string;
                if (!string.IsNullOrEmpty(selectedId))
                    break;
            }

            if (string.IsNullOrEmpty(selectedId))
                return;

            var index = -1;
            for (var i = 0; i < roster.Count; i++)
            {
                var info = roster[i];
                if (info == null)
                    continue;
                var id = AccessTools.Field(info.GetType(), "id")?.GetValue(info) as string
                         ?? AccessTools.Property(info.GetType(), "id")?.GetValue(info) as string;
                if (string.Equals(id, selectedId, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
                return;

            ScrollIndexIntoView(grid, index);
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("ScrollSelectionIntoView failed: " + ex.Message);
        }
    }

    private static System.Collections.IList? FindRoster(object menuManager)
    {
        var type = menuManager.GetType();
        foreach (var name in new[] { "qby", "Characters", "characters", "Roster" })
        {
            var value = AccessTools.Field(type, name)?.GetValue(menuManager)
                        ?? AccessTools.Property(type, name)?.GetValue(menuManager);
            if (value is System.Collections.IList list)
                return list;
        }

        foreach (var field in AccessTools.GetDeclaredFields(type))
        {
            if (!typeof(System.Collections.IList).IsAssignableFrom(field.FieldType))
                continue;
            if (field.GetValue(menuManager) is System.Collections.IList list && list.Count > 0)
            {
                var first = list[0];
                if (first != null && first.GetType().Name.Contains("CharacterInfo"))
                    return list;
            }
        }

        return null;
    }

    private static RectTransform EnsureHierarchy(
        Component grid,
        RectTransform gridRt,
        bool doubles,
        out RectTransform viewportRt)
    {
        if (grid.transform.parent != null &&
            grid.transform.parent.name == ViewportName &&
            grid.transform.parent.parent != null &&
            grid.transform.parent.parent.name == ScrollRootName)
        {
            viewportRt = (RectTransform)grid.transform.parent;
            var existingRoot = (RectTransform)grid.transform.parent.parent;
            ApplyPanelAnchors(existingRoot, doubles);
            return existingRoot;
        }

        var originalParent = grid.transform.parent;
        var siblingIndex = grid.transform.GetSiblingIndex();

        // Preserve the grid's pre-wrap panel rect (Initialize only tweaks anchorMax).
        var savedMin = gridRt.anchorMin;
        var savedMax = gridRt.anchorMax;
        var savedPivot = gridRt.pivot;
        var savedOffsetMin = gridRt.offsetMin;
        var savedOffsetMax = gridRt.offsetMax;
        var savedPos = gridRt.anchoredPosition;
        var savedSize = gridRt.sizeDelta;

        var scrollRootGo = new GameObject(ScrollRootName, typeof(RectTransform));
        var scrollRootRt = scrollRootGo.GetComponent<RectTransform>();
        scrollRootGo.transform.SetParent(originalParent, false);
        scrollRootGo.transform.SetSiblingIndex(siblingIndex);

        scrollRootRt.anchorMin = savedMin;
        scrollRootRt.anchorMax = new Vector2(doubles ? 0.7f : Mathf.Max(savedMax.x, 0.7f), savedMax.y);
        if (!doubles)
            scrollRootRt.anchorMax = new Vector2(1f, savedMax.y);
        scrollRootRt.pivot = savedPivot;
        scrollRootRt.offsetMin = savedOffsetMin;
        scrollRootRt.offsetMax = savedOffsetMax;
        scrollRootRt.anchoredPosition = savedPos;
        scrollRootRt.sizeDelta = savedSize;
        scrollRootRt.localScale = Vector3.one;
        scrollRootRt.localRotation = Quaternion.identity;

        var viewportGo = new GameObject(ViewportName, typeof(RectTransform));
        viewportRt = viewportGo.GetComponent<RectTransform>();
        viewportGo.transform.SetParent(scrollRootGo.transform, false);
        StretchFull(viewportRt);
        if (viewportGo.GetComponent<RectMask2D>() == null)
            viewportGo.AddComponent<RectMask2D>();

        grid.transform.SetParent(viewportGo.transform, false);
        return scrollRootRt;
    }

    private static void ApplyPanelAnchors(RectTransform rt, bool doubles)
    {
        // Match CharacterMenuManager.Initialize: stretch left→right (or 70% in doubles).
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(doubles ? 0.7f : 1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    private static void ConfigureContent(RectTransform gridRt)
    {
        gridRt.anchorMin = new Vector2(0f, 1f);
        gridRt.anchorMax = new Vector2(1f, 1f);
        gridRt.pivot = new Vector2(0.5f, 1f);
        gridRt.anchoredPosition = Vector2.zero;
        gridRt.offsetMin = new Vector2(0f, gridRt.offsetMin.y);
        gridRt.offsetMax = new Vector2(0f, 0f);
        gridRt.localScale = Vector3.one;
    }

    private static void ResizeContent(Component grid, RectTransform gridRt, RectTransform scrollRootRt)
    {
        var cellSize = ReadVector2Field(grid, "CellSize", new Vector2(96f, 96f));
        var minSpacing = ReadIntField(grid, "MinSpacing", 8);
        var childCount = grid.transform.childCount;
        if (childCount <= 0)
            return;

        var width = scrollRootRt.rect.width;
        if (width < 8f)
            return;

        var cols = Mathf.Max(1, Mathf.FloorToInt((width - minSpacing) / (cellSize.x + minSpacing)));
        var rows = Mathf.Max(1, Mathf.CeilToInt(childCount / (float)cols));
        var spacing = (width - cellSize.x * cols) / (cols + 1);
        if (spacing < 0f)
            spacing = minSpacing;

        var height = spacing + rows * (cellSize.y + spacing);
        var viewportHeight = Mathf.Max(scrollRootRt.rect.height, 1f);
        height = Mathf.Max(height, viewportHeight);

        gridRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        gridRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        if (grid is LayoutGroup layout)
            layout.CalculateLayoutInputHorizontal();
        LayoutRebuilder.ForceRebuildLayoutImmediate(gridRt);
    }

    private static void ConfigureScrollRect(GameObject scrollRoot, RectTransform viewportRt, RectTransform contentRt)
    {
        var scroll = scrollRoot.GetComponent<ScrollRect>() ?? scrollRoot.AddComponent<ScrollRect>();
        scroll.viewport = viewportRt;
        scroll.content = contentRt;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        scroll.inertia = true;
        scroll.decelerationRate = 0.135f;
        scroll.verticalScrollbar = null;
        scroll.horizontalScrollbar = null;
    }

    private static void ScrollIndexIntoView(Component grid, int index)
    {
        var scroll = grid.GetComponentInParent<ScrollRect>();
        var gridRt = grid.GetComponent<RectTransform>();
        if (scroll == null || scroll.viewport == null || gridRt == null)
            return;

        var cellSize = ReadVector2Field(grid, "CellSize", new Vector2(96f, 96f));
        var minSpacing = ReadIntField(grid, "MinSpacing", 8);
        var width = Mathf.Max(1f, scroll.viewport.rect.width);
        if (width < 8f)
            return;

        var cols = Mathf.Max(1, Mathf.FloorToInt((width - minSpacing) / (cellSize.x + minSpacing)));
        var row = index / cols;
        var spacing = (width - cellSize.x * cols) / (cols + 1);
        if (spacing < 0f)
            spacing = minSpacing;

        var contentHeight = Mathf.Max(1f, gridRt.rect.height);
        var viewportHeight = Mathf.Max(1f, scroll.viewport.rect.height);
        if (contentHeight <= viewportHeight + 1f)
        {
            scroll.verticalNormalizedPosition = 1f;
            return;
        }

        var rowTop = spacing + row * (cellSize.y + spacing);
        var rowBottom = rowTop + cellSize.y;
        var scrollable = contentHeight - viewportHeight;

        var currentNorm = scroll.verticalNormalizedPosition;
        var currentOffset = (1f - currentNorm) * scrollable;
        var visibleTop = currentOffset;
        var visibleBottom = currentOffset + viewportHeight;

        var targetOffset = currentOffset;
        if (rowTop < visibleTop)
            targetOffset = rowTop - spacing;
        else if (rowBottom > visibleBottom)
            targetOffset = rowBottom - viewportHeight + spacing;

        targetOffset = Mathf.Clamp(targetOffset, 0f, scrollable);
        scroll.verticalNormalizedPosition = 1f - (targetOffset / scrollable);
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    private static Vector2 ReadVector2Field(Component component, string name, Vector2 fallback)
    {
        var field = AccessTools.Field(component.GetType(), name);
        if (field?.GetValue(component) is Vector2 value)
            return value;
        return fallback;
    }

    private static int ReadIntField(Component component, string name, int fallback)
    {
        var field = AccessTools.Field(component.GetType(), name);
        if (field == null)
            return fallback;
        var value = field.GetValue(component);
        return value switch
        {
            int i => i,
            float f => Mathf.RoundToInt(f),
            _ => fallback
        };
    }
}

[HarmonyPatch]
internal static class CharacterGridScrollNavPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("CharacterMenuManager"), "jgi")
        ?? throw new MissingMethodException("CharacterMenuManager.jgi");

    [HarmonyPostfix]
    private static void Postfix(object __instance)
    {
        CharacterGridScroll.ScrollSelectionIntoView(__instance);
    }
}
