namespace TodoApi.Models;

public class Todo
{
    public int Id { get; set; }                // 主鍵
    public string Title { get; set; } = "";    // 事項內容
    public bool IsDone { get; set; }           // 完成與否
}
