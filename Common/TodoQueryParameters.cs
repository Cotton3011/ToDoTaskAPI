namespace ToDoTaskAPI.Common;

/// <summary>
/// Todo 一覧取得時のクエリパラメータ（検索・フィルター・ソート・ページネーション）
/// </summary>
public class TodoQueryParameters
{
    /// <summary>タイトル部分一致検索</summary>
    public string? Search { get; set; }

    /// <summary>完了状態でフィルター（null の場合は全件）</summary>
    public bool? IsCompleted { get; set; }

    /// <summary>ソート対象: CreatedAt / DueDate</summary>
    public string SortBy { get; set; } = "CreatedAt";

    /// <summary>ソート方向: asc / desc</summary>
    public string SortDirection { get; set; } = "desc";

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
