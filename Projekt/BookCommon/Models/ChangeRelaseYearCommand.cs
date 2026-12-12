namespace BookCommon.Models;

public class ChangeRelaseYearCommand
{
    public Guid BookId { get; set; }
    public int ReleaseYear { get; set; }
}

