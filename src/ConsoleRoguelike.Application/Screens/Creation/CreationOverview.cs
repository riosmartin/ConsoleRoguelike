using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Creation;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Creation;

internal class CreationOverview : ScreenObject
{
    private const int TableWidth = 98;
    private const int HalfTableWidth = 46;
    private const int ListChromeHeight = 3;
    private readonly ListScreen<OverviewRow, OverviewRow>[] _tables;
    private readonly ListDetailsScreen<OverviewRow, OverviewRow> _details;
    private OverviewRow _selected;
    private int _activeTable;

    public CharacterAttribute? SelectedAttribute => _selected?.Attribute;

    public CreationOverview(CharacterDraft draft, int height)
    {
        List<OverviewRow> attributes = new();
        foreach (CharacterAttribute attribute in Enum.GetValues<CharacterAttribute>())
        {
            var identity = GameIdentities.Instance.CharacterAttributeIdentityProvider.Get(attribute);
            attributes.Add(new OverviewRow(identity.Name, () => draft.Hero.GetAttribute(attribute).ToString(), identity.Description, attribute));
        }
        List<OverviewRow> resources = new();
        foreach (CharacterResource resource in Enum.GetValues<CharacterResource>())
        {
            string name = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resource).Name;
            resources.Add(new OverviewRow(name, () => draft.Hero.GetResourceMaxValue(resource).ToString(),
                                          GameTexts.Instance.Get("creation-resource-description")));
        }
        List<OverviewRow> stats = new();
        foreach (CharacterStat stat in Enum.GetValues<CharacterStat>())
        {
            var identity = GameIdentities.Instance.StatIdentityProvider.Get(stat);
            stats.Add(new OverviewRow(identity.Name, () => GameTexts.Instance.FormatDecimal(draft.Hero.GetStat(stat), "0.##"), identity.Description));
        }

        const int gap = 1;
        int topTableHeight = Math.Max(attributes.Count, resources.Count) + ListChromeHeight;
        ListScreen<OverviewRow, OverviewRow> attributesTable = CreateTable(GameTexts.Instance.Get("creation-attributes-title"), HalfTableWidth,
            topTableHeight, GameTexts.Instance.Get("creation-attribute"), GameTexts.Instance.Get("creation-value"), attributes);
        ListScreen<OverviewRow, OverviewRow> resourcesTable = CreateTable(GameTexts.Instance.Get("creation-resources-title"), TableWidth - HalfTableWidth - 4 - gap,
            topTableHeight, GameTexts.Instance.Get("creation-resource"), GameTexts.Instance.Get("creation-maximum"), resources);
        resourcesTable.Position = new Point(attributesTable.Width + gap, 0);
        int statsTop = resourcesTable.Height;
        ListScreen<OverviewRow, OverviewRow> statsTable = CreateTable(GameTexts.Instance.Get("creation-stats-title"), TableWidth, height - statsTop, GameTexts.Instance.Get("creation-stat"), GameTexts.Instance.Get("creation-value"), stats);
        statsTable.Position = new Point(0, statsTop);

        _details = new(49, height, new() { new OverviewDetails() }, new(), null, null, draft.Hero, null);
        _details.Position = new Point(statsTable.Width + gap, 0);
        Children.Add(_details);
        _tables = new[] { attributesTable, resourcesTable, statsTable };
        for (int i = 0; i < _tables.Length; i++)
        {
            int tableIndex = i;
            _tables[i].OnSelectedRowsUpdated += (rows, _) => Select(tableIndex, rows.FirstOrDefault());
            Children.Add(_tables[i]);
        }
        attributesTable.SelectVisibleRow(0);
    }

    private static ListScreen<OverviewRow, OverviewRow> CreateTable(string title, int width, int height, string nameHeader, string valueHeader,
                                                                    List<OverviewRow> rows)
    {
        ListScreen<OverviewRow, OverviewRow> table = new(title, width, height,
            new() { new OverviewColumn(nameHeader, width - 13, x => x.Name), new OverviewColumn(valueHeader, 10, x => x.Value()) },
            new ListOptions(false));
        table.SetData(rows);
        return table;
    }

    private void Select(int tableIndex, OverviewRow row)
    {
        if (tableIndex != _activeTable)
        {
            if (row is null)
                return;
            int previous = _activeTable;
            _activeTable = tableIndex;
            _tables[previous].ClearSelection();
        }

        _selected = row;
        if (row is null)
            _details.PrintNullSelection();
        else
            _details.PrintParent(row);
    }

    public void MoveBetweenTables(int direction)
    {
        int next = (_activeTable + direction + _tables.Length) % _tables.Length;
        _tables[next].SelectVisibleRow(0);
    }

    public void MoveSelection(int direction) => _tables[_activeTable].MoveSelection(direction);

    public void Refresh()
    {
        foreach (var table in _tables)
            table.RefreshSelection();
    }

    private record OverviewRow(string Name, Func<string> Value, string Description, CharacterAttribute? Attribute = null) : Parent<OverviewRow>
    {
        public List<OverviewRow> Children { get; } = new();
    }

    private record OverviewColumn(string Header, int Width, Func<OverviewRow, string> Format) : ListColumn<OverviewRow, OverviewRow>
    {
        public ColoredString GetHeader() => new(Header);
        public ColoredString GetParentContent(OverviewRow row) => new(Format(row));
        public ColoredString GetChildContent(OverviewRow row) => GetParentContent(row);
    }

    private class OverviewDetails : ElementDetailsWriter<OverviewRow>
    {
        public void Write(OverviewRow element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface surface)
        {
            ListDetailsWriterUtils.CreateDefaultLabel(element.Name, new Point(1, row++), Color.AnsiWhiteBright, controls);
            foreach (string line in StringSplit.SplitElegantly(element.Description, 43))
                ListDetailsWriterUtils.CreateDefaultLabel(line, new Point(1, row++), Color.White, controls);
        }
    }
}
