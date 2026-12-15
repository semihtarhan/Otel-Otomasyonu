using System.ComponentModel;

namespace Nocturnia.Controls;

/// <summary>DataGridView sütun başlığına tıklayarak sıralama yapılabilen liste.</summary>
public sealed class SortableBindingList<T> : BindingList<T>
{
    private bool _isSorted;
    private ListSortDirection _direction;
    private PropertyDescriptor? _property;

    public SortableBindingList(IList<T> items) : base(items) { }

    protected override bool SupportsSortingCore => true;
    protected override bool IsSortedCore => _isSorted;
    protected override ListSortDirection SortDirectionCore => _direction;
    protected override PropertyDescriptor? SortPropertyCore => _property;

    protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
    {
        if (Items is not List<T> list) return;
        var comparer = Comparer<object?>.Create((a, b) =>
        {
            var va = a is null ? null : prop.GetValue(a);
            var vb = b is null ? null : prop.GetValue(b);
            if (va is null && vb is null) return 0;
            if (va is null) return -1;
            if (vb is null) return 1;
            return va is IComparable ca ? ca.CompareTo(vb) : string.CompareOrdinal(va.ToString(), vb.ToString());
        });
        list.Sort((x, y) => direction == ListSortDirection.Ascending ? comparer.Compare(x, y) : comparer.Compare(y, x));
        _property = prop;
        _direction = direction;
        _isSorted = true;
        OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
    }

    protected override void RemoveSortCore()
    {
        _isSorted = false;
        _property = null;
    }
}
