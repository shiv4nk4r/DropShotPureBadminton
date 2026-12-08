using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace DropShot.Plugin;

/// <summary>
/// Keyboard/gamepad selection scrolling for the character grid.
/// Does not reparent or replace ScrollRect (that previously collapsed the UI).
/// Shifts CustomGridLayout rows via a Y offset and clips with RectMask2D.
/// </summary>
internal static class CharacterGridScroll
{
    private const string ScrollRootName = "DropShotCharacterScroll";
    private const string ViewportName = "DropShotScrollViewport";

    /// <summary>Pixels to shift layout upward (positive = show lower rows).</summary>
    private static float _scrollOffsetY;
    private static int _cols = 5;
    private static float _cellY = 96f;
    private static float _spacingY = 8f;
    private static float _viewportHeight = 800f;
    private static Component? _grid;

    public static float ScrollOffsetY => _scrollOffsetY;

    public static void EnsureScrollable(object menuManager)
    {
        RestoreOriginalHierarchy(menuManager);

        var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
        if (gridObj is not Component grid)
            return;

        var gridRt = grid.GetComponent<RectTransform>();
        if (gridRt == null)
            return;

        var width = gridRt.rect.width;
        var height = gridRt.rect.height;
        if (width < 32f || height < 32f)
        {
            DropShotPlugin.Log.LogWarning(
                $"Character grid scroll skipped — grid rect not ready ({width:0}x{height:0}).");
            return;
        }

        _grid = grid;
        _viewportHeight = height;

        if (grid.GetComponent<RectMask2D>() == null)
            grid.gameObject.AddComponent<RectMask2D>();

        CacheLayoutMetrics(grid, width);
        _scrollOffsetY = 0f;
        ForceRelayout(grid);

        var rows = Mathf.Max(1, Mathf.CeilToInt(grid.transform.childCount / (float)Mathf.Max(1, _cols)));
        var contentH = _spacingY + rows * (_cellY + _spacingY);
        DropShotPlugin.Log.LogInfo(
            $"Character grid selection-scroll ready: children={grid.transform.childCount}, " +
            $"cols={_cols}, rows={rows}, viewportH={height:0}, contentH={contentH:0}");
    }

    public static IEnumerator EnsureScrollableWhenReady(object menuManager)
    {
        for (var i = 0; i < 8; i++)
        {
            yield return null;
            EnsureScrollable(menuManager);
            if (_grid != null && _viewportHeight >= 32f && _cols > 0)
            {
                ScrollSelectionIntoView(menuManager);
                yield break;
            }
        }
    }

    public static void ScrollSelectionIntoView(object menuManager)
    {
        try
        {
            var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
            if (gridObj is not Component grid)
                return;

            _grid = grid;
            var gridRt = grid.GetComponent<RectTransform>();
            if (gridRt != null && gridRt.rect.height >= 32f)
                _viewportHeight = gridRt.rect.height;

            CacheLayoutMetrics(grid, gridRt != null ? Mathf.Max(32f, gridRt.rect.width) : 800f);

            // Prefer the index just assigned by navigation (most reliable).
            var index = FindSelectedIndex(menuManager);
            if (index < 0)
                return;

            ScrollIndexIntoView(index);
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("ScrollSelectionIntoView failed: " + ex.Message);
        }
    }

    public static void ApplyLayoutOffset(Component grid)
    {
        if (_grid != null && !ReferenceEquals(grid, _grid))
            return;
        if (_scrollOffsetY <= 0.01f)
            return;

        // CustomGridLayout places children with SetChildAlongAxis from the TOP.
        // Re-apply vertical insets with scroll subtracted so lower rows move into view.
        var cellSize = ReadVector2Field(grid, "CellSize", new Vector2(96f, 96f));
        var setChild = AccessTools.Method(typeof(LayoutGroup), "SetChildAlongAxis",
            new[] { typeof(RectTransform), typeof(int), typeof(float), typeof(float) });
        if (setChild == null)
            return;

        var nkw = AccessTools.Property(grid.GetType(), "nkw")?.GetValue(grid) as int? ?? _cols;
        if (nkw <= 0)
            nkw = _cols;
        if (nkw <= 0)
            return;

        var width = ((RectTransform)grid.transform).rect.width;
        var spacing = (width - cellSize.x * nkw) / (nkw + 1);
        if (spacing < 0f)
            spacing = ReadIntField(grid, "MinSpacing", 8);

        var layout = grid as LayoutGroup;
        if (layout == null)
            return;

        var rectChildren = AccessTools.Property(typeof(LayoutGroup), "rectChildren")?.GetValue(layout) as System.Collections.IList;
        if (rectChildren == null)
            return;

        for (var i = 0; i < rectChildren.Count; i++)
        {
            if (rectChildren[i] is not RectTransform rect)
                continue;
            var row = i / nkw;
            var pos2 = spacing + (cellSize.y + spacing) * row - _scrollOffsetY;
            setChild.Invoke(layout, new object[] { rect, 1, pos2, cellSize.y });
        }
    }

    public static void RestoreOriginalHierarchy(object menuManager)
    {
        try
        {
            var gridObj = AccessTools.Field(menuManager.GetType(), "CharactersGrid")?.GetValue(menuManager);
            if (gridObj is not Component grid)
                return;

            var gridRt = grid.GetComponent<RectTransform>();
            if (gridRt == null)
                return;

            if (grid.transform.parent == null || grid.transform.parent.name != ViewportName)
                return;

            var viewport = grid.transform.parent;
            var scrollRoot = viewport.parent;
            if (scrollRoot == null || scrollRoot.name != ScrollRootName)
                return;

            var originalParent = scrollRoot.parent;
            var siblingIndex = scrollRoot.GetSiblingIndex();
            var rootRt = scrollRoot as RectTransform;

            grid.transform.SetParent(originalParent, false);
            grid.transform.SetSiblingIndex(siblingIndex);

            if (rootRt != null)
            {
                gridRt.anchorMin = rootRt.anchorMin;
                gridRt.anchorMax = rootRt.anchorMax;
                gridRt.pivot = rootRt.pivot;
                gridRt.anchoredPosition = rootRt.anchoredPosition;
                gridRt.sizeDelta = rootRt.sizeDelta;
                gridRt.offsetMin = rootRt.offsetMin;
                gridRt.offsetMax = rootRt.offsetMax;
                gridRt.localScale = Vector3.one;
            }

            var doubles = AccessTools.Field(menuManager.GetType(), "qbz")?.GetValue(menuManager) as bool? ?? false;
            var max = gridRt.anchorMax;
            gridRt.anchorMax = new Vector2(doubles ? 0.7f : 1f, max.y);

            UnityEngine.Object.Destroy(scrollRoot.gameObject);
            DropShotPlugin.Log.LogInfo("Removed legacy character grid scroll wrapper.");
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("Failed restoring character grid hierarchy: " + ex.Message);
        }
    }

    private static void ScrollIndexIntoView(int index)
    {
        if (_grid == null || _cols <= 0)
            return;

        var row = index / _cols;
        var rowStride = _cellY + _spacingY;
        var visibleRows = Mathf.Max(1, Mathf.FloorToInt((_viewportHeight - _spacingY) / Mathf.Max(1f, rowStride)));
        var contentRows = Mathf.Max(1, Mathf.CeilToInt(_grid.transform.childCount / (float)_cols));
        var maxOffset = Mathf.Max(0f, (contentRows - visibleRows) * rowStride);

        // Keep a 1-row margin when possible.
        var firstVisible = Mathf.FloorToInt(_scrollOffsetY / rowStride);
        var lastVisible = firstVisible + visibleRows - 1;

        float target = _scrollOffsetY;
        if (row < firstVisible)
            target = row * rowStride;
        else if (row > lastVisible)
            target = Math.Max(0f, (row - visibleRows + 1) * rowStride);

        target = Mathf.Clamp(target, 0f, maxOffset);
        if (Mathf.Abs(target - _scrollOffsetY) < 0.5f)
            return;

        _scrollOffsetY = target;
        ForceRelayout(_grid);
        DropShotPlugin.Log.LogInfo($"Selection scroll → index={index} row={row} offsetY={_scrollOffsetY:0}");
    }

    private static int FindSelectedIndex(object menuManager)
    {
        var roster = AccessTools.Property(menuManager.GetType(), "qby")?.GetValue(menuManager) as System.Collections.IList
                     ?? AccessTools.Field(menuManager.GetType(), "qby")?.GetValue(menuManager) as System.Collections.IList;
        var players = AccessTools.Field(menuManager.GetType(), "Players")?.GetValue(menuManager) as System.Collections.IEnumerable
                      ?? AccessTools.Property(menuManager.GetType(), "Players")?.GetValue(menuManager) as System.Collections.IEnumerable;
        if (roster == null || players == null)
            return -1;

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
            return -1;

        for (var i = 0; i < roster.Count; i++)
        {
            var info = roster[i];
            if (info == null)
                continue;
            var id = AccessTools.Field(info.GetType(), "id")?.GetValue(info) as string
                     ?? AccessTools.Property(info.GetType(), "id")?.GetValue(info) as string;
            if (string.Equals(id, selectedId, StringComparison.Ordinal))
                return i;
        }

        return -1;
    }

    private static void CacheLayoutMetrics(Component grid, float width)
    {
        var cellSize = ReadVector2Field(grid, "CellSize", new Vector2(96f, 96f));
        var minSpacing = ReadIntField(grid, "MinSpacing", 8);
        _cellY = cellSize.y;

        var nkw = AccessTools.Property(grid.GetType(), "nkw")?.GetValue(grid) as int?;
        if (nkw is > 0)
            _cols = nkw.Value;
        else
            _cols = Mathf.Max(1, Mathf.FloorToInt((width - minSpacing) / (cellSize.x + minSpacing)));

        var spacing = (width - cellSize.x * _cols) / (_cols + 1);
        _spacingY = spacing < 0f ? minSpacing : spacing;
    }

    private static void ForceRelayout(Component grid)
    {
        if (grid is LayoutGroup layout)
            layout.CalculateLayoutInputHorizontal(); // postfix applies scroll offset
        else
            ApplyLayoutOffset(grid);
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
internal static class CharacterGridLayoutScrollPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("CustomGridLayout"), "CalculateLayoutInputHorizontal")
        ?? throw new MissingMethodException("CustomGridLayout.CalculateLayoutInputHorizontal");

    [HarmonyPostfix]
    private static void Postfix(object __instance)
    {
        if (__instance is Component grid)
            CharacterGridScroll.ApplyLayoutOffset(grid);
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
