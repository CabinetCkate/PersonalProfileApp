using PersonalProfileApp.Models;

namespace PersonalProfileApp.Models;

public class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; set; } = Array.Empty<Student>();
    public string? SearchString { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}
